using Microsoft.AspNetCore.Mvc;
using HotelBookingTool.Services;
using HotelBookingTool.Models;
using HotelBookingTool.Models.ViewModels;

namespace HotelBookingTool.Controllers
{
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly IBookingService _bookingService;

        public RoomController(IRoomService roomService, IBookingService bookingService)
        {
            _roomService = roomService;
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index(string? roomTypeFilter, bool showActiveOnly = true)
        {
            var rooms = await _roomService.GetAllRoomsAsync();

            if (showActiveOnly)
            {
                rooms = rooms.Where(r => r.IsActive).ToList();
            }

            if (!string.IsNullOrEmpty(roomTypeFilter))
            {
                rooms = rooms.Where(r => r.RoomType.Equals(roomTypeFilter, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var roomTypes = await _roomService.GetRoomTypesAsync();

            var viewModel = new RoomIndexViewModel
            {
                Rooms = rooms,
                RoomTypeFilter = roomTypeFilter,
                ShowActiveOnly = showActiveOnly,
                RoomTypes = roomTypes
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            // Get booking information for this room
            var allBookings = await _bookingService.GetBookingsByRoomIdAsync(id);
            var recentBookings = allBookings.Where(b => b.CheckOutDate >= DateTime.Today.AddDays(-30)).ToList();
            var upcomingBookings = allBookings.Where(b => b.CheckInDate > DateTime.Today).ToList();

            var hasActiveBookings = allBookings.Any(b => b.IsActive && b.CheckOutDate > DateTime.Now);

            var viewModel = new RoomDetailsViewModel
            {
                Room = room,
                RecentBookings = recentBookings,
                UpcomingBookings = upcomingBookings,
                CanEdit = true,
                CanDelete = !hasActiveBookings,
                TotalRevenue = allBookings.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.TotalAmount),
                TotalBookings = allBookings.Count,
                AverageOccupancyRate = CalculateOccupancyRate(allBookings)
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            var viewModel = new CreateRoomViewModel();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoomViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var room = new Room
                {
                    RoomType = model.RoomType,
                    Capacity = model.Capacity,
                    BasePrice = model.BasePrice,
                    Description = model.Description,
                    Amenities = model.Amenities,
                    IsActive = model.IsActive
                };

                await _roomService.CreateRoomAsync(room);

                TempData["SuccessMessage"] = "Room created successfully.";
                return RedirectToAction(nameof(Details), new { id = room.RoomId });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            // Check if room has active bookings
            var bookings = await _bookingService.GetBookingsByRoomIdAsync(id);
            var hasActiveBookings = bookings.Any(b => b.IsActive && b.CheckOutDate > DateTime.Now);

            var viewModel = new EditRoomViewModel
            {
                RoomId = room.RoomId,
                RoomType = room.RoomType,
                Capacity = room.Capacity,
                BasePrice = room.BasePrice,
                Description = room.Description,
                Amenities = room.Amenities,
                IsActive = room.IsActive,
                HasActiveBookings = hasActiveBookings,
                TotalBookings = bookings.Count
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditRoomViewModel model)
        {
            if (id != model.RoomId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var room = new Room
                {
                    RoomId = model.RoomId,
                    RoomType = model.RoomType,
                    Capacity = model.Capacity,
                    BasePrice = model.BasePrice,
                    Description = model.Description,
                    Amenities = model.Amenities,
                    IsActive = model.IsActive
                };

                await _roomService.UpdateRoomAsync(room);

                TempData["SuccessMessage"] = "Room updated successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _roomService.DeleteRoomAsync(id);
                
                if (success)
                {
                    TempData["SuccessMessage"] = "Room deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Unable to delete room.";
                }
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Availability()
        {
            var viewModel = new RoomAvailabilityViewModel
            {
                CheckInDate = DateTime.Today.AddDays(1),
                CheckOutDate = DateTime.Today.AddDays(2),
                RoomTypes = await _roomService.GetRoomTypesAsync()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Availability(RoomAvailabilityViewModel model)
        {
            model.RoomTypes = await _roomService.GetRoomTypesAsync();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var availableRooms = await _roomService.GetAvailableRoomsAsync(model.CheckInDate, model.CheckOutDate);

            // Apply filters
            if (!string.IsNullOrEmpty(model.RoomTypeFilter))
            {
                availableRooms = availableRooms.Where(r => r.RoomType.Equals(model.RoomTypeFilter, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (model.MinCapacity.HasValue)
            {
                availableRooms = availableRooms.Where(r => r.Capacity >= model.MinCapacity.Value).ToList();
            }

            if (model.MaxPrice.HasValue)
            {
                availableRooms = availableRooms.Where(r => r.BasePrice <= model.MaxPrice.Value).ToList();
            }

            model.AvailableRooms = availableRooms.OrderBy(r => r.BasePrice).ToList();
            model.SearchPerformed = true;

            return View(model);
        }

        // AJAX endpoint for getting room types
        [HttpGet]
        public async Task<IActionResult> GetRoomTypes()
        {
            var roomTypes = await _roomService.GetRoomTypesAsync();
            return Json(roomTypes);
        }

        private double CalculateOccupancyRate(List<Booking> bookings)
        {
            if (!bookings.Any()) return 0;

            var lastYear = DateTime.Today.AddYears(-1);
            var recentBookings = bookings.Where(b => b.CheckInDate >= lastYear && b.Status != BookingStatus.Cancelled).ToList();

            if (!recentBookings.Any()) return 0;

            var totalNights = recentBookings.Sum(b => (b.CheckOutDate - b.CheckInDate).Days);
            var daysInPeriod = (DateTime.Today - lastYear).Days;

            return Math.Round((double)totalNights / daysInPeriod * 100, 2);
        }
    }
} 