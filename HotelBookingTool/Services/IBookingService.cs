using HotelBookingTool.Models;
using HotelBookingTool.Models.DTOs;

namespace HotelBookingTool.Services
{
    public interface IBookingService
    {
        Task<List<Booking>> GetAllBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int id);
        Task<BookingResult> CreateBookingAsync(CreateBookingRequest request);
        Task<BookingResult> UpdateBookingAsync(int id, CreateBookingRequest request);
        Task<bool> DeleteBookingAsync(int id);
        Task<List<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<Booking>> GetBookingsByRoomIdAsync(int roomId);
        Task<List<Booking>> GetBookingsByGuestEmailAsync(string email);
        Task<BookingResult> CreateRecurringBookingsAsync(CreateBookingRequest request);
        Task<ValidationResult> ValidateBookingRequestAsync(CreateBookingRequest request, int? existingBookingId = null);
        Task<decimal> CalculateBookingAmountAsync(int roomId, DateTime checkIn, DateTime checkOut);
    }
} 