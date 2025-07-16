using HotelBookingTool.Data;
using HotelBookingTool.Models;
using HotelBookingTool.Models.DTOs;

namespace HotelBookingTool.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly ISpecialRequestRepository _specialRequestRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            IRoomRepository roomRepository,
            IGuestRepository guestRepository,
            ISpecialRequestRepository specialRequestRepository)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
            _guestRepository = guestRepository;
            _specialRequestRepository = specialRequestRepository;
        }

        public async Task<List<Booking>> GetAllBookingsAsync()
        {
            var bookings = await _bookingRepository.GetAllBookingsAsync();
            
            // Populate navigation properties
            foreach (var booking in bookings)
            {
                booking.Room = await _roomRepository.GetRoomByIdAsync(booking.RoomId);
                booking.Guest = await _guestRepository.GetGuestByIdAsync(booking.GuestId);
                booking.SpecialRequests = await _specialRequestRepository.GetRequestsByBookingIdAsync(booking.BookingId);
            }
            
            return bookings;
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(id);
            if (booking != null)
            {
                booking.Room = await _roomRepository.GetRoomByIdAsync(booking.RoomId);
                booking.Guest = await _guestRepository.GetGuestByIdAsync(booking.GuestId);
                booking.SpecialRequests = await _specialRequestRepository.GetRequestsByBookingIdAsync(booking.BookingId);
            }
            return booking;
        }

        public async Task<BookingResult> CreateBookingAsync(CreateBookingRequest request)
        {
            // Validate the request
            var validationResult = await ValidateBookingRequestAsync(request);
            if (!validationResult.IsValid)
            {
                return new BookingResult { Success = false, Errors = validationResult.Errors };
            }

            // Check room availability
            var isAvailable = await _bookingRepository.IsRoomAvailableAsync(
                request.RoomId, request.CheckInDate, request.CheckOutDate);
            
            if (!isAvailable)
            {
                return new BookingResult 
                { 
                    Success = false, 
                    Errors = new List<string> { "Room is not available for the selected dates" } 
                };
            }

            // Find or create guest
            var guest = await _guestRepository.GetGuestByEmailAsync(request.ContactEmail);
            if (guest == null)
            {
                guest = new Guest
                {
                    Name = request.GuestName,
                    Email = request.ContactEmail,
                    Phone = request.ContactPhone
                };
                guest = await _guestRepository.CreateGuestAsync(guest);
            }

            // Calculate total amount
            var totalAmount = await CalculateBookingAmountAsync(request.RoomId, request.CheckInDate, request.CheckOutDate);

            // Create the booking
            var booking = new Booking
            {
                GuestId = guest.GuestId,
                GuestName = request.GuestName,
                ContactEmail = request.ContactEmail,
                ContactPhone = request.ContactPhone,
                CheckInDate = request.CheckInDate,
                CheckOutDate = request.CheckOutDate,
                RoomId = request.RoomId,
                Status = BookingStatus.Confirmed,
                IsRecurring = request.IsRecurring,
                Notes = request.Notes,
                TotalAmount = totalAmount
            };

            var createdBooking = await _bookingRepository.CreateBookingAsync(booking);

            // Add special requests
            foreach (var specialRequest in request.SpecialRequests)
            {
                specialRequest.BookingId = createdBooking.BookingId;
                await _specialRequestRepository.CreateRequestAsync(specialRequest);
            }

            // Handle recurring bookings
            if (request.IsRecurring && request.RecurrencePattern != null)
            {
                await CreateRecurringBookingsAsync(request);
            }

            return new BookingResult 
            { 
                Success = true, 
                Booking = createdBooking, 
                Message = "Booking created successfully" 
            };
        }

        public async Task<BookingResult> UpdateBookingAsync(int id, CreateBookingRequest request)
        {
            var existingBooking = await _bookingRepository.GetBookingByIdAsync(id);
            if (existingBooking == null)
            {
                return new BookingResult 
                { 
                    Success = false, 
                    Errors = new List<string> { "Booking not found" } 
                };
            }

            // Validate the request
            var validationResult = await ValidateBookingRequestAsync(request, id);
            if (!validationResult.IsValid)
            {
                return new BookingResult { Success = false, Errors = validationResult.Errors };
            }

            // Check room availability (excluding current booking)
            var isAvailable = await _bookingRepository.IsRoomAvailableAsync(
                request.RoomId, request.CheckInDate, request.CheckOutDate, id);
            
            if (!isAvailable)
            {
                return new BookingResult 
                { 
                    Success = false, 
                    Errors = new List<string> { "Room is not available for the selected dates" } 
                };
            }

            // Update booking
            existingBooking.GuestName = request.GuestName;
            existingBooking.ContactEmail = request.ContactEmail;
            existingBooking.ContactPhone = request.ContactPhone;
            existingBooking.CheckInDate = request.CheckInDate;
            existingBooking.CheckOutDate = request.CheckOutDate;
            existingBooking.RoomId = request.RoomId;
            existingBooking.Notes = request.Notes;
            existingBooking.TotalAmount = await CalculateBookingAmountAsync(request.RoomId, request.CheckInDate, request.CheckOutDate);

            var updatedBooking = await _bookingRepository.UpdateBookingAsync(existingBooking);

            return new BookingResult 
            { 
                Success = true, 
                Booking = updatedBooking, 
                Message = "Booking updated successfully" 
            };
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(id);
            if (booking == null) return false;

            // Delete associated special requests
            var requests = await _specialRequestRepository.GetRequestsByBookingIdAsync(id);
            foreach (var request in requests)
            {
                await _specialRequestRepository.DeleteRequestAsync(request.RequestId);
            }

            return await _bookingRepository.DeleteBookingAsync(id);
        }

        public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate);
        }

        public async Task<List<Booking>> GetBookingsByRoomIdAsync(int roomId)
        {
            return await _bookingRepository.GetBookingsByRoomIdAsync(roomId);
        }

        public async Task<List<Booking>> GetBookingsByGuestEmailAsync(string email)
        {
            var guest = await _guestRepository.GetGuestByEmailAsync(email);
            if (guest == null) return new List<Booking>();
            
            return await _bookingRepository.GetBookingsByGuestIdAsync(guest.GuestId);
        }

        public async Task<BookingResult> CreateRecurringBookingsAsync(CreateBookingRequest request)
        {
            if (request.RecurrencePattern == null)
            {
                return new BookingResult 
                { 
                    Success = false, 
                    Errors = new List<string> { "Recurrence pattern is required for recurring bookings" } 
                };
            }

            var bookings = new List<Booking>();
            var currentDate = request.CheckInDate;
            var daysDifference = (request.CheckOutDate - request.CheckInDate).Days;
            var occurrenceCount = 0;
            var maxOccurrences = request.RecurrencePattern.MaxOccurrences ?? 52; // Default to 1 year

            while (currentDate <= (request.RecurrencePattern.EndDate ?? DateTime.Today.AddYears(1)) 
                   && occurrenceCount < maxOccurrences)
            {
                var checkOutDate = currentDate.AddDays(daysDifference);
                
                // Check if room is available for this occurrence
                var isAvailable = await _bookingRepository.IsRoomAvailableAsync(
                    request.RoomId, currentDate, checkOutDate);

                if (isAvailable)
                {
                    var bookingRequest = new CreateBookingRequest
                    {
                        GuestName = request.GuestName,
                        ContactEmail = request.ContactEmail,
                        ContactPhone = request.ContactPhone,
                        CheckInDate = currentDate,
                        CheckOutDate = checkOutDate,
                        RoomId = request.RoomId,
                        IsRecurring = false, // Individual occurrences are not recurring
                        Notes = request.Notes + " (Recurring booking)"
                    };

                    var result = await CreateBookingAsync(bookingRequest);
                    if (result.Success && result.Booking != null)
                    {
                        bookings.Add(result.Booking);
                    }
                }

                // Move to next occurrence based on frequency
                currentDate = GetNextOccurrenceDate(currentDate, request.RecurrencePattern);
                occurrenceCount++;
            }

            return new BookingResult 
            { 
                Success = true, 
                Message = $"Created {bookings.Count} recurring bookings" 
            };
        }

        public async Task<ValidationResult> ValidateBookingRequestAsync(CreateBookingRequest request, int? existingBookingId = null)
        {
            var errors = new List<string>();

            // Validate dates
            if (request.CheckInDate >= request.CheckOutDate)
                errors.Add("Check-in date must be before check-out date");

            if (request.CheckInDate < DateTime.Today)
                errors.Add("Check-in date cannot be in the past");

            if ((request.CheckOutDate - request.CheckInDate).Days > 365)
                errors.Add("Booking cannot exceed 365 days");

            // Validate guest information
            if (string.IsNullOrWhiteSpace(request.GuestName))
                errors.Add("Guest name is required");

            if (string.IsNullOrWhiteSpace(request.ContactEmail))
                errors.Add("Contact email is required");

            // Validate room exists
            var room = await _roomRepository.GetRoomByIdAsync(request.RoomId);
            if (room == null)
                errors.Add("Selected room does not exist");
            else if (!room.IsActive)
                errors.Add("Selected room is not active");

            return new ValidationResult { IsValid = errors.Count == 0, Errors = errors };
        }

        public async Task<decimal> CalculateBookingAmountAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var room = await _roomRepository.GetRoomByIdAsync(roomId);
            if (room == null) return 0;

            var nights = (checkOut - checkIn).Days;
            var baseAmount = room.BasePrice * nights;

            // Apply seasonal pricing adjustments (simple logic)
            var seasonalMultiplier = GetSeasonalMultiplier(checkIn);
            
            return baseAmount * seasonalMultiplier;
        }

        private DateTime GetNextOccurrenceDate(DateTime currentDate, RecurrencePattern pattern)
        {
            return pattern.Frequency switch
            {
                RecurrenceFrequency.Daily => currentDate.AddDays(pattern.Interval),
                RecurrenceFrequency.Weekly => currentDate.AddDays(7 * pattern.Interval),
                RecurrenceFrequency.Monthly => currentDate.AddMonths(pattern.Interval),
                RecurrenceFrequency.Yearly => currentDate.AddYears(pattern.Interval),
                _ => currentDate.AddDays(1)
            };
        }

        private decimal GetSeasonalMultiplier(DateTime date)
        {
            // Simple seasonal pricing: summer months cost more
            var month = date.Month;
            return month switch
            {
                6 or 7 or 8 => 1.3m, // Summer: 30% increase
                12 or 1 or 2 => 1.2m, // Winter holidays: 20% increase
                3 or 4 or 5 => 1.1m, // Spring: 10% increase
                _ => 1.0m // Fall: base price
            };
        }
    }
} 