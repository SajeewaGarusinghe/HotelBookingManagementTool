using HotelBookingTool.Data;
using HotelBookingTool.Models;
using System.Linq;

namespace HotelBookingTool.Services
{
    public class PatternAnalysisService : IPatternAnalysisService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;

        public PatternAnalysisService(IBookingRepository bookingRepository, IRoomRepository roomRepository)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
        }

        public async Task<List<BookingPattern>> AnalyzeHistoricalPatternsAsync(DateTime startDate, DateTime endDate, int? roomId = null)
        {
            var bookings = await _bookingRepository.GetAllBookingsAsync();
            var rooms = await _roomRepository.GetAllRoomsAsync();

            if (roomId.HasValue)
            {
                rooms = rooms.Where(r => r.RoomId == roomId.Value).ToList();
            }

            var patterns = new List<BookingPattern>();

            // Create a pattern for each day and room combination
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                foreach (var room in rooms)
                {
                    var dailyBookings = bookings.Where(b =>
                        b.RoomId == room.RoomId &&
                        b.CheckInDate.Date <= date &&
                        b.CheckOutDate.Date > date &&
                        b.Status != BookingStatus.Cancelled).ToList();

                    var pattern = new BookingPattern
                    {
                        Date = date,
                        RoomId = room.RoomId,
                        RoomType = room.RoomType,
                        IsBooked = dailyBookings.Any(),
                        Price = CalculateDynamicPrice(room, date, dailyBookings.Count),
                        DayOfWeek = date.DayOfWeek,
                        Month = date.Month,
                        DayOfMonth = date.Day,
                        IsWeekend = date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday,
                        IsHoliday = IsHoliday(date)
                    };

                    patterns.Add(pattern);
                }
            }

            return patterns;
        }

        public async Task<SeasonalTrends> AnalyzeSeasonalTrendsAsync(string? roomType = null)
        {
            var oneYearAgo = DateTime.Today.AddYears(-1);
            var patterns = await AnalyzeHistoricalPatternsAsync(oneYearAgo, DateTime.Today);

            if (!string.IsNullOrEmpty(roomType))
            {
                patterns = patterns.Where(p => p.RoomType.Contains(roomType, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var monthlyOccupancy = patterns
                .GroupBy(p => p.Month)
                .ToDictionary(g => g.Key, g => g.Count(p => p.IsBooked) / (double)g.Count());

            var dayOfWeekOccupancy = patterns
                .GroupBy(p => p.DayOfWeek)
                .ToDictionary(g => g.Key, g => g.Count(p => p.IsBooked) / (double)g.Count());

            var weekendPatterns = patterns.Where(p => p.IsWeekend).ToList();
            var weekdayPatterns = patterns.Where(p => !p.IsWeekend).ToList();

            var weekendOccupancy = weekendPatterns.Count > 0 ? weekendPatterns.Count(p => p.IsBooked) / (double)weekendPatterns.Count : 0;
            var weekdayOccupancy = weekdayPatterns.Count > 0 ? weekdayPatterns.Count(p => p.IsBooked) / (double)weekdayPatterns.Count : 0;

            var peakMonth = monthlyOccupancy.Any() ? monthlyOccupancy.OrderByDescending(kvp => kvp.Value).First().Key : 1;
            var lowMonth = monthlyOccupancy.Any() ? monthlyOccupancy.OrderBy(kvp => kvp.Value).First().Key : 1;

            return new SeasonalTrends
            {
                MonthlyOccupancy = monthlyOccupancy,
                DayOfWeekOccupancy = dayOfWeekOccupancy,
                WeekendOccupancy = weekendOccupancy,
                WeekdayOccupancy = weekdayOccupancy,
                PeakMonth = peakMonth,
                LowMonth = lowMonth
            };
        }

        private decimal CalculateDynamicPrice(Room room, DateTime date, int bookingCount)
        {
            var basePrice = room.BasePrice;
            var demandMultiplier = 1.0m;

            // Weekend premium
            if (date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                demandMultiplier += 0.2m;

            // Holiday premium
            if (IsHoliday(date))
                demandMultiplier += 0.3m;

            // Seasonal adjustments
            var seasonMultiplier = GetSeasonalMultiplier(date.Month);
            demandMultiplier *= seasonMultiplier;

            // High demand adjustment
            if (bookingCount > 0)
                demandMultiplier += 0.1m * bookingCount;

            return basePrice * demandMultiplier;
        }

        private bool IsHoliday(DateTime date)
        {
            // Simple holiday detection - you can expand this
            var holidays = new[]
            {
                new DateTime(date.Year, 1, 1),   // New Year
                new DateTime(date.Year, 12, 25), // Christmas
                new DateTime(date.Year, 12, 26), // Boxing Day
                new DateTime(date.Year, 11, 28), // Thanksgiving (approximate)
                new DateTime(date.Year, 7, 4),   // Independence Day (US)
            };

            return holidays.Any(h => h.Date == date.Date);
        }

        private decimal GetSeasonalMultiplier(int month)
        {
            // Peak tourist seasons
            if (month >= 6 && month <= 8) return 1.3m; // Summer
            if (month == 12 || month == 1) return 1.2m; // Winter holidays
            if (month >= 3 && month <= 5) return 1.1m; // Spring
            return 1.0m; // Fall
        }
    }
} 