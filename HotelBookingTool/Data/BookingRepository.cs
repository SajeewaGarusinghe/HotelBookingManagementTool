using HotelBookingTool.Models;

namespace HotelBookingTool.Data
{
    public class BookingRepository : IBookingRepository
    {
        private static List<Booking> _bookings = new List<Booking>();
        private static int _nextId = 1;

        public async Task<List<Booking>> GetAllBookingsAsync()
        {
            await Task.Delay(1); // Simulate async operation
            return _bookings.OrderBy(b => b.CheckInDate).ToList();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            await Task.Delay(1);
            return _bookings.FirstOrDefault(b => b.BookingId == id);
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            await Task.Delay(1);
            booking.BookingId = _nextId++;
            booking.CreatedDate = DateTime.Now;
            _bookings.Add(booking);
            return booking;
        }

        public async Task<Booking> UpdateBookingAsync(Booking booking)
        {
            await Task.Delay(1);
            var existingBooking = _bookings.FirstOrDefault(b => b.BookingId == booking.BookingId);
            if (existingBooking != null)
            {
                var index = _bookings.IndexOf(existingBooking);
                _bookings[index] = booking;
            }
            return booking;
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            await Task.Delay(1);
            var booking = _bookings.FirstOrDefault(b => b.BookingId == id);
            if (booking != null)
            {
                _bookings.Remove(booking);
                return true;
            }
            return false;
        }

        public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            await Task.Delay(1);
            return _bookings.Where(b => 
                b.CheckInDate <= endDate && b.CheckOutDate >= startDate)
                .OrderBy(b => b.CheckInDate)
                .ToList();
        }

        public async Task<List<Booking>> GetRecurringBookingsAsync()
        {
            await Task.Delay(1);
            return _bookings.Where(b => b.IsRecurring).ToList();
        }

        public async Task<List<Booking>> GetBookingsByRoomIdAsync(int roomId)
        {
            await Task.Delay(1);
            return _bookings.Where(b => b.RoomId == roomId).OrderBy(b => b.CheckInDate).ToList();
        }

        public async Task<List<Booking>> GetBookingsByGuestIdAsync(int guestId)
        {
            await Task.Delay(1);
            return _bookings.Where(b => b.GuestId == guestId).OrderBy(b => b.CheckInDate).ToList();
        }

        public async Task<List<Booking>> GetBookingsByStatusAsync(BookingStatus status)
        {
            await Task.Delay(1);
            return _bookings.Where(b => b.Status == status).OrderBy(b => b.CheckInDate).ToList();
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            await Task.Delay(1);
            var conflictingBookings = _bookings.Where(b =>
                b.RoomId == roomId &&
                b.IsActive &&
                (excludeBookingId == null || b.BookingId != excludeBookingId) &&
                b.CheckInDate < checkOut &&
                b.CheckOutDate > checkIn);

            return !conflictingBookings.Any();
        }

        // Helper method to clear data (useful for testing)
        public static void ClearData()
        {
            _bookings.Clear();
            _nextId = 1;
        }
    }
} 