using Microsoft.AspNetCore.Mvc;
using HotelBookingTool.Services;
using HotelBookingTool.Models;
using HotelBookingTool.Models.ViewModels;
using HotelBookingTool.Models.DTOs;

namespace HotelBookingTool.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly IReportService _reportService;

        public BookingController(
            IBookingService bookingService,
            IRoomService roomService,
            IReportService reportService)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _reportService = reportService;
        }

        public async Task<IActionResult> Index(string? statusFilter, DateTime? dateFrom, DateTime? dateTo, string? searchTerm)
        {
            var bookings = await _bookingService.GetAllBookingsAsync();

            // Apply filters
            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<BookingStatus>(statusFilter, out var status))
            {
                bookings = bookings.Where(b => b.Status == status).ToList();
            }

            if (dateFrom.HasValue)
            {
                bookings = bookings.Where(b => b.CheckInDate >= dateFrom.Value).ToList();
            }

            if (dateTo.HasValue)
            {
                bookings = bookings.Where(b => b.CheckOutDate <= dateTo.Value).ToList();
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                bookings = bookings.Where(b => 
                    b.GuestName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    b.ContactEmail.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (b.Room != null && b.Room.RoomType.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))).ToList();
            }

            var viewModel = new BookingIndexViewModel
            {
                Bookings = bookings,
                StatusFilter = statusFilter,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SearchTerm = searchTerm
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var viewModel = new BookingDetailsViewModel
            {
                Booking = booking,
                SpecialRequests = booking.SpecialRequests.ToList(),
                CanEdit = booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed,
                CanCancel = booking.Status != BookingStatus.Cancelled && booking.Status != BookingStatus.CheckedOut
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new CreateBookingViewModel
            {
                CheckInDate = DateTime.Today.AddDays(1),
                CheckOutDate = DateTime.Today.AddDays(2),
                AvailableRooms = await _roomService.GetAvailableRoomsAsync(DateTime.Today.AddDays(1), DateTime.Today.AddDays(2))
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableRooms = await _roomService.GetAvailableRoomsAsync(model.CheckInDate, model.CheckOutDate);
                return View(model);
            }

            // Create the booking request
            var request = new CreateBookingRequest
            {
                GuestName = model.GuestName,
                ContactEmail = model.ContactEmail,
                ContactPhone = model.ContactPhone,
                CheckInDate = model.CheckInDate,
                CheckOutDate = model.CheckOutDate,
                RoomId = model.RoomId,
                IsRecurring = model.IsRecurring,
                Notes = model.Notes
            };

            // Add special requests
            foreach (var specialRequestVM in model.SpecialRequests)
            {
                request.SpecialRequests.Add(new SpecialRequest
                {
                    RequestType = specialRequestVM.RequestType,
                    Description = specialRequestVM.Description,
                    Priority = specialRequestVM.Priority,
                    Notes = specialRequestVM.Notes
                });
            }

            // Add recurrence pattern if recurring
            if (model.IsRecurring && model.RecurrencePattern != null)
            {
                request.RecurrencePattern = new RecurrencePattern
                {
                    Frequency = model.RecurrencePattern.Frequency,
                    Interval = model.RecurrencePattern.Interval,
                    EndDate = model.RecurrencePattern.EndDate,
                    MaxOccurrences = model.RecurrencePattern.MaxOccurrences,
                    DaysOfWeek = model.RecurrencePattern.DaysOfWeek
                };
            }

            var result = await _bookingService.CreateBookingAsync(request);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id = result.Booking!.BookingId });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            model.AvailableRooms = await _roomService.GetAvailableRoomsAsync(model.CheckInDate, model.CheckOutDate);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var viewModel = new EditBookingViewModel
            {
                BookingId = booking.BookingId,
                GuestName = booking.GuestName,
                ContactEmail = booking.ContactEmail,
                ContactPhone = booking.ContactPhone,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                RoomId = booking.RoomId,
                IsRecurring = booking.IsRecurring,
                Notes = booking.Notes,
                Status = booking.Status,
                CreatedDate = booking.CreatedDate,
                TotalAmount = booking.TotalAmount,
                AvailableRooms = await _roomService.GetAvailableRoomsAsync(booking.CheckInDate, booking.CheckOutDate)
            };

            // Add current room to available rooms if not already there
            if (booking.Room != null && !viewModel.AvailableRooms.Any(r => r.RoomId == booking.RoomId))
            {
                viewModel.AvailableRooms.Add(booking.Room);
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditBookingViewModel model)
        {
            if (id != model.BookingId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.AvailableRooms = await _roomService.GetAvailableRoomsAsync(model.CheckInDate, model.CheckOutDate);
                return View(model);
            }

            var request = new CreateBookingRequest
            {
                GuestName = model.GuestName,
                ContactEmail = model.ContactEmail,
                ContactPhone = model.ContactPhone,
                CheckInDate = model.CheckInDate,
                CheckOutDate = model.CheckOutDate,
                RoomId = model.RoomId,
                Notes = model.Notes
            };

            var result = await _bookingService.UpdateBookingAsync(id, request);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }

            model.AvailableRooms = await _roomService.GetAvailableRoomsAsync(model.CheckInDate, model.CheckOutDate);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _bookingService.DeleteBookingAsync(id);
            
            if (success)
            {
                TempData["SuccessMessage"] = "Booking deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to delete booking.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> WeeklyReport(DateTime? startDate)
        {
            var reportDate = startDate ?? DateTime.Today;
            var report = await _reportService.GenerateWeeklyReportAsync(reportDate);
            
            var viewModel = new WeeklyReportViewModel
            {
                StartDate = report.StartDate,
                EndDate = report.EndDate,
                Days = report.Days,
                TotalBookings = report.TotalBookings,
                TotalRequests = report.TotalRequests,
                TotalRevenue = report.TotalRevenue,
                BookingsByRoomType = await _reportService.GetBookingCountByRoomTypeAsync(report.StartDate, report.EndDate),
                RequestsByType = await _reportService.GetRequestCountByTypeAsync(report.StartDate, report.EndDate)
            };

            return View(viewModel);
        }

        // AJAX endpoint for getting available rooms
        [HttpGet]
        public async Task<IActionResult> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            var rooms = await _roomService.GetAvailableRoomsAsync(checkIn, checkOut);
            return Json(rooms.Select(r => new { value = r.RoomId, text = $"{r.RoomType} - ${r.BasePrice}/night" }));
        }

        // AJAX endpoint for calculating estimated total
        [HttpGet]
        public async Task<IActionResult> CalculateTotal(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var total = await _bookingService.CalculateBookingAmountAsync(roomId, checkIn, checkOut);
            return Json(new { total = total.ToString("C") });
        }

        // Change booking status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, BookingStatus status)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Create update request with current data but new status
            var request = new CreateBookingRequest
            {
                GuestName = booking.GuestName,
                ContactEmail = booking.ContactEmail,
                ContactPhone = booking.ContactPhone,
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                RoomId = booking.RoomId,
                Notes = booking.Notes
            };

            // Update the status in the booking object before updating
            booking.Status = status;
            var result = await _bookingService.UpdateBookingAsync(id, request);

            if (result.Success)
            {
                TempData["SuccessMessage"] = $"Booking status changed to {status}.";
            }
            else
            {
                TempData["ErrorMessage"] = "Unable to change booking status.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // Cancel booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Use the ChangeStatus method to cancel the booking
            return await ChangeStatus(id, BookingStatus.Cancelled);
        }
    }
} 