using HotelBookingTool.Data;
using HotelBookingTool.Models;
using HotelBookingTool.Models.DTOs;

namespace HotelBookingTool.Services
{
    public class ReportService : IReportService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ISpecialRequestRepository _specialRequestRepository;
        private readonly IRoomRepository _roomRepository;

        public ReportService(
            IBookingRepository bookingRepository,
            ISpecialRequestRepository specialRequestRepository,
            IRoomRepository roomRepository)
        {
            _bookingRepository = bookingRepository;
            _specialRequestRepository = specialRequestRepository;
            _roomRepository = roomRepository;
        }

        public async Task<WeeklyReportData> GenerateWeeklyReportAsync(DateTime startDate)
        {
            // Calculate start of week (Monday)
            var daysFromMonday = (int)startDate.DayOfWeek - 1;
            if (daysFromMonday < 0) daysFromMonday += 7;
            var weekStart = startDate.AddDays(-daysFromMonday).Date;
            var weekEnd = weekStart.AddDays(6);

            return await GenerateWeeklyReportAsync(weekStart, weekEnd);
        }

        public async Task<WeeklyReportData> GenerateWeeklyReportAsync(DateTime startDate, DateTime endDate)
        {
            var report = new WeeklyReportData
            {
                StartDate = startDate,
                EndDate = endDate
            };

            // Get all bookings and requests for the date range
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate.AddDays(1));
            var requests = await _specialRequestRepository.GetRequestsByDateRangeAsync(startDate, endDate.AddDays(1));

            // Populate navigation properties for bookings
            foreach (var booking in bookings)
            {
                booking.Room = await _roomRepository.GetRoomByIdAsync(booking.RoomId);
            }

            // Group by days
            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var dayData = new DayData
                {
                    Date = date,
                    Bookings = bookings.Where(b => 
                        b.CheckInDate.Date <= date && b.CheckOutDate.Date > date).ToList(),
                    SpecialRequests = requests.Where(r => 
                        r.RequestDate.Date == date).ToList()
                };

                report.Days.Add(dayData);
            }

            // Calculate totals
            report.TotalBookings = bookings.Count;
            report.TotalRequests = requests.Count;
            report.TotalRevenue = bookings.Sum(b => b.TotalAmount);

            return report;
        }

        public async Task<List<DayData>> GetWeeklyBookingsAsync(DateTime startDate)
        {
            var weekEnd = startDate.AddDays(6);
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, weekEnd.AddDays(1));
            var requests = await _specialRequestRepository.GetRequestsByDateRangeAsync(startDate, weekEnd.AddDays(1));

            var weeklyData = new List<DayData>();

            for (var date = startDate; date <= weekEnd; date = date.AddDays(1))
            {
                var dayData = new DayData
                {
                    Date = date,
                    Bookings = bookings.Where(b => 
                        b.CheckInDate.Date <= date && b.CheckOutDate.Date > date).ToList(),
                    SpecialRequests = requests.Where(r => 
                        r.RequestDate.Date == date).ToList()
                };

                weeklyData.Add(dayData);
            }

            return weeklyData;
        }

        public async Task<Dictionary<string, int>> GetBookingCountByRoomTypeAsync(DateTime startDate, DateTime endDate)
        {
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate.AddDays(1));
            var roomTypeCounts = new Dictionary<string, int>();

            foreach (var booking in bookings)
            {
                var room = await _roomRepository.GetRoomByIdAsync(booking.RoomId);
                if (room != null)
                {
                    if (roomTypeCounts.ContainsKey(room.RoomType))
                        roomTypeCounts[room.RoomType]++;
                    else
                        roomTypeCounts[room.RoomType] = 1;
                }
            }

            return roomTypeCounts.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
        }

        public async Task<Dictionary<string, int>> GetRequestCountByTypeAsync(DateTime startDate, DateTime endDate)
        {
            var requests = await _specialRequestRepository.GetRequestsByDateRangeAsync(startDate, endDate.AddDays(1));
            
            return requests.GroupBy(r => r.RequestType)
                          .ToDictionary(g => g.Key, g => g.Count())
                          .OrderByDescending(x => x.Value)
                          .ToDictionary(x => x.Key, x => x.Value);
        }

        public async Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate)
        {
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate.AddDays(1));
            return bookings.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.TotalAmount);
        }
    }
} 