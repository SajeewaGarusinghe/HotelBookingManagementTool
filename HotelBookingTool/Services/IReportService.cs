using HotelBookingTool.Models.DTOs;

namespace HotelBookingTool.Services
{
    public interface IReportService
    {
        Task<WeeklyReportData> GenerateWeeklyReportAsync(DateTime startDate);
        Task<WeeklyReportData> GenerateWeeklyReportAsync(DateTime startDate, DateTime endDate);
        Task<List<DayData>> GetWeeklyBookingsAsync(DateTime startDate);
        Task<Dictionary<string, int>> GetBookingCountByRoomTypeAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, int>> GetRequestCountByTypeAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
    }
} 