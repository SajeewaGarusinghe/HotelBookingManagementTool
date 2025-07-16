using HotelBookingTool.Data;
using HotelBookingTool.Models;

namespace HotelBookingTool.Services
{
    public class DataInitializationService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IGuestRepository _guestRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly ISpecialRequestRepository _specialRequestRepository;

        public DataInitializationService(
            IRoomRepository roomRepository,
            IGuestRepository guestRepository,
            IBookingRepository bookingRepository,
            ISpecialRequestRepository specialRequestRepository)
        {
            _roomRepository = roomRepository;
            _guestRepository = guestRepository;
            _bookingRepository = bookingRepository;
            _specialRequestRepository = specialRequestRepository;
        }

        public async Task InitializeAsync()
        {
            // Clear existing data
            ClearAllData();

            // Create sample data
            await CreateSampleRoomsAsync();
            await CreateSampleGuestsAsync();
            await CreateSampleBookingsAsync();
            await CreateSampleSpecialRequestsAsync();
        }

        private async Task CreateSampleRoomsAsync()
        {
            var rooms = new[]
            {
                new Room
                {
                    RoomType = "Standard",
                    Capacity = 2,
                    BasePrice = 100.00m,
                    Description = "Comfortable standard room with twin beds, private bathroom, and city view.",
                    Amenities = new List<string> { "WiFi", "TV", "Air Conditioning", "Private Bathroom" },
                    IsActive = true
                },
                new Room
                {
                    RoomType = "Standard",
                    Capacity = 2,
                    BasePrice = 100.00m,
                    Description = "Another comfortable standard room with queen bed and garden view.",
                    Amenities = new List<string> { "WiFi", "TV", "Air Conditioning", "Private Bathroom", "Garden View" },
                    IsActive = true
                },
                new Room
                {
                    RoomType = "Deluxe",
                    Capacity = 3,
                    BasePrice = 150.00m,
                    Description = "Spacious deluxe room with king bed, seating area, and mountain view.",
                    Amenities = new List<string> { "WiFi", "TV", "Air Conditioning", "Mini Bar", "Mountain View", "Seating Area" },
                    IsActive = true
                },
                new Room
                {
                    RoomType = "Deluxe",
                    Capacity = 3,
                    BasePrice = 150.00m,
                    Description = "Deluxe room with modern amenities and balcony.",
                    Amenities = new List<string> { "WiFi", "TV", "Air Conditioning", "Mini Bar", "Balcony", "Safe" },
                    IsActive = true
                },
                new Room
                {
                    RoomType = "Suite",
                    Capacity = 4,
                    BasePrice = 250.00m,
                    Description = "Luxurious suite with separate living room, premium amenities, and ocean view.",
                    Amenities = new List<string> { "WiFi", "TV", "Air Conditioning", "Mini Bar", "Ocean View", "Living Room", "Premium Bathroom", "Room Service" },
                    IsActive = true
                },
                new Room
                {
                    RoomType = "Suite",
                    Capacity = 6,
                    BasePrice = 300.00m,
                    Description = "Executive suite with two bedrooms, kitchenette, and premium services.",
                    Amenities = new List<string> { "WiFi", "TV", "Air Conditioning", "Mini Bar", "Kitchenette", "Two Bedrooms", "Premium Services", "Concierge Access" },
                    IsActive = true
                }
            };

            foreach (var room in rooms)
            {
                await _roomRepository.CreateRoomAsync(room);
            }
        }

        private async Task CreateSampleGuestsAsync()
        {
            var guests = new[]
            {
                new Guest
                {
                    Name = "John Smith",
                    Email = "john.smith@email.com",
                    Phone = "+1-555-0101",
                    PreferredRoomType = "Deluxe",
                    LoyaltyStatus = "Gold"
                },
                new Guest
                {
                    Name = "Sarah Johnson",
                    Email = "sarah.j@email.com",
                    Phone = "+1-555-0102",
                    PreferredRoomType = "Suite",
                    LoyaltyStatus = "Platinum"
                },
                new Guest
                {
                    Name = "Michael Brown",
                    Email = "m.brown@email.com",
                    Phone = "+1-555-0103",
                    PreferredRoomType = "Standard",
                    LoyaltyStatus = "Silver"
                },
                new Guest
                {
                    Name = "Emily Davis",
                    Email = "emily.davis@email.com",
                    Phone = "+1-555-0104",
                    PreferredRoomType = "Deluxe",
                    LoyaltyStatus = "Gold"
                },
                new Guest
                {
                    Name = "Robert Wilson",
                    Email = "r.wilson@email.com",
                    Phone = "+1-555-0105",
                    PreferredRoomType = "Suite",
                    LoyaltyStatus = "Standard"
                }
            };

            foreach (var guest in guests)
            {
                await _guestRepository.CreateGuestAsync(guest);
            }
        }

        private async Task CreateSampleBookingsAsync()
        {
            var today = DateTime.Today;
            var bookings = new[]
            {
                // Past bookings
                new Booking
                {
                    GuestId = 1,
                    GuestName = "John Smith",
                    ContactEmail = "john.smith@email.com",
                    ContactPhone = "+1-555-0101",
                    CheckInDate = today.AddDays(-10),
                    CheckOutDate = today.AddDays(-7),
                    RoomId = 1,
                    Status = BookingStatus.CheckedOut,
                    TotalAmount = 300.00m,
                    Notes = "Business trip"
                },
                new Booking
                {
                    GuestId = 2,
                    GuestName = "Sarah Johnson",
                    ContactEmail = "sarah.j@email.com",
                    ContactPhone = "+1-555-0102",
                    CheckInDate = today.AddDays(-5),
                    CheckOutDate = today.AddDays(-2),
                    RoomId = 5,
                    Status = BookingStatus.CheckedOut,
                    TotalAmount = 750.00m,
                    Notes = "Anniversary celebration"
                },
                
                // Current bookings
                new Booking
                {
                    GuestId = 3,
                    GuestName = "Michael Brown",
                    ContactEmail = "m.brown@email.com",
                    ContactPhone = "+1-555-0103",
                    CheckInDate = today.AddDays(-1),
                    CheckOutDate = today.AddDays(2),
                    RoomId = 2,
                    Status = BookingStatus.CheckedIn,
                    TotalAmount = 300.00m,
                    Notes = "Conference attendance"
                },
                
                // Future bookings
                new Booking
                {
                    GuestId = 4,
                    GuestName = "Emily Davis",
                    ContactEmail = "emily.davis@email.com",
                    ContactPhone = "+1-555-0104",
                    CheckInDate = today.AddDays(3),
                    CheckOutDate = today.AddDays(6),
                    RoomId = 3,
                    Status = BookingStatus.Confirmed,
                    TotalAmount = 450.00m,
                    Notes = "Vacation with family"
                },
                new Booking
                {
                    GuestId = 5,
                    GuestName = "Robert Wilson",
                    ContactEmail = "r.wilson@email.com",
                    ContactPhone = "+1-555-0105",
                    CheckInDate = today.AddDays(7),
                    CheckOutDate = today.AddDays(10),
                    RoomId = 6,
                    Status = BookingStatus.Confirmed,
                    TotalAmount = 900.00m,
                    Notes = "Extended business stay"
                },
                
                // This week's bookings for weekly report
                new Booking
                {
                    GuestId = 1,
                    GuestName = "John Smith",
                    ContactEmail = "john.smith@email.com",
                    ContactPhone = "+1-555-0101",
                    CheckInDate = GetMondayOfCurrentWeek(),
                    CheckOutDate = GetMondayOfCurrentWeek().AddDays(2),
                    RoomId = 4,
                    Status = BookingStatus.CheckedOut,
                    TotalAmount = 300.00m,
                    Notes = "Weekly business trip"
                },
                new Booking
                {
                    GuestId = 2,
                    GuestName = "Sarah Johnson",
                    ContactEmail = "sarah.j@email.com",
                    ContactPhone = "+1-555-0102",
                    CheckInDate = GetMondayOfCurrentWeek().AddDays(2),
                    CheckOutDate = GetMondayOfCurrentWeek().AddDays(5),
                    RoomId = 5,
                    Status = BookingStatus.Confirmed,
                    TotalAmount = 750.00m,
                    Notes = "Weekend getaway"
                }
            };

            foreach (var booking in bookings)
            {
                await _bookingRepository.CreateBookingAsync(booking);
            }
        }

        private async Task CreateSampleSpecialRequestsAsync()
        {
            var requests = new[]
            {
                new SpecialRequest
                {
                    BookingId = 1,
                    RequestType = "Room Service",
                    Description = "Extra towels and pillows",
                    Priority = RequestPriority.Low,
                    Status = RequestStatus.Completed,
                    Notes = "Delivered at 3 PM"
                },
                new SpecialRequest
                {
                    BookingId = 2,
                    RequestType = "Special Occasion",
                    Description = "Anniversary setup with flowers and champagne",
                    Priority = RequestPriority.High,
                    Status = RequestStatus.Completed,
                    Notes = "Setup completed before arrival"
                },
                new SpecialRequest
                {
                    BookingId = 3,
                    RequestType = "Dietary",
                    Description = "Vegetarian breakfast options",
                    Priority = RequestPriority.Medium,
                    Status = RequestStatus.InProgress,
                    Notes = "Informed restaurant"
                },
                new SpecialRequest
                {
                    BookingId = 4,
                    RequestType = "Transportation",
                    Description = "Airport pickup service",
                    Priority = RequestPriority.High,
                    Status = RequestStatus.Pending,
                    Notes = "Flight arrives at 2 PM"
                },
                new SpecialRequest
                {
                    BookingId = 5,
                    RequestType = "Business",
                    Description = "Late checkout and meeting room access",
                    Priority = RequestPriority.Medium,
                    Status = RequestStatus.Pending,
                    Notes = "Meeting scheduled for 11 AM"
                },
                new SpecialRequest
                {
                    BookingId = 6,
                    RequestType = "Accessibility",
                    Description = "Wheelchair accessible bathroom setup",
                    Priority = RequestPriority.High,
                    Status = RequestStatus.Completed,
                    Notes = "Room prepared"
                },
                new SpecialRequest
                {
                    BookingId = 7,
                    RequestType = "Dining",
                    Description = "In-room dining for romantic dinner",
                    Priority = RequestPriority.Medium,
                    Status = RequestStatus.Pending,
                    Notes = "Requested for Friday evening"
                }
            };

            foreach (var request in requests)
            {
                await _specialRequestRepository.CreateRequestAsync(request);
            }
        }

        private DateTime GetMondayOfCurrentWeek()
        {
            var today = DateTime.Today;
            var daysFromMonday = (int)today.DayOfWeek - 1;
            if (daysFromMonday < 0) daysFromMonday += 7;
            return today.AddDays(-daysFromMonday);
        }

        private void ClearAllData()
        {
            BookingRepository.ClearData();
            RoomRepository.ClearData();
            GuestRepository.ClearData();
            SpecialRequestRepository.ClearData();
        }
    }
} 