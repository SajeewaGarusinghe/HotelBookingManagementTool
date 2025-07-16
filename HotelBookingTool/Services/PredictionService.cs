using HotelBookingTool.Data;
using HotelBookingTool.Models;
using System.Linq;

namespace HotelBookingTool.Services
{
    public interface IPredictionService
    {
        Task<AvailabilityPrediction> PredictAvailabilityAsync(int roomId, DateTime targetDate, int daysToAnalyze = 90);
        Task<PricingPrediction> PredictPricingTrendsAsync(int roomId, DateTime startDate, DateTime endDate);
        Task<List<BookingTrend>> AnalyzeBookingTrendsAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, double>> GetSeasonalPatternsAsync(string roomType);
        Task<List<PeakPeriod>> IdentifyPeakPeriodsAsync(DateTime startDate, DateTime endDate);
    }

    public class PredictionService : IPredictionService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;

        public PredictionService(IBookingRepository bookingRepository, IRoomRepository roomRepository)
        {
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
        }

        public async Task<AvailabilityPrediction> PredictAvailabilityAsync(int roomId, DateTime targetDate, int daysToAnalyze = 90)
        {
            var room = await _roomRepository.GetRoomByIdAsync(roomId);
            if (room == null)
            {
                return new AvailabilityPrediction
                {
                    RoomId = roomId,
                    PredictionDate = targetDate,
                    AvailabilityProbability = 0,
                    Confidence = 0,
                    RecommendedAction = "Room not found",
                    InfluencingFactors = new List<string> { "Room not found" },
                    Metrics = new PredictionMetrics
                    {
                        AccuracyScore = 0,
                        DataPointsUsed = 0,
                        LastUpdated = DateTime.Now,
                        ModelVersion = "1.0"
                    }
                };
            }

            // Get historical bookings for pattern analysis
            var historicalEndDate = DateTime.Today;
            var historicalStartDate = historicalEndDate.AddDays(-daysToAnalyze);
            var historicalBookings = await _bookingRepository.GetBookingsByDateRangeAsync(historicalStartDate, historicalEndDate);
            
            // Filter for this room and active bookings
            var roomBookings = historicalBookings.Where(b => b.RoomId == roomId && b.IsActive).ToList();

            // Analyze seasonal patterns
            var seasonalPattern = AnalyzeSeasonalPattern(roomBookings, targetDate);
            
            // Analyze day-of-week patterns
            var dayOfWeekPattern = AnalyzeDayOfWeekPattern(roomBookings, targetDate.DayOfWeek);
            
            // Analyze advance booking patterns
            var advanceBookingPattern = AnalyzeAdvanceBookingPattern(roomBookings, targetDate);

            // Calculate prediction confidence based on available data
            var confidence = CalculatePredictionConfidence(roomBookings.Count, daysToAnalyze);
            
            // Generate availability probability (0.0 = definitely not available, 1.0 = definitely available)
            var availabilityProbability = (seasonalPattern + dayOfWeekPattern + advanceBookingPattern) / 3;
            
            // Ensure probability is between 0 and 1
            availabilityProbability = Math.Max(0, Math.Min(1, availabilityProbability));

            // Create influencing factors list
            var influencingFactors = new List<string>();
            if (seasonalPattern < 0.3) influencingFactors.Add("High seasonal demand");
            if (dayOfWeekPattern < 0.3) influencingFactors.Add($"High demand on {targetDate.DayOfWeek}s");
            if (advanceBookingPattern < 0.3) influencingFactors.Add("Typically booked well in advance");
            if (influencingFactors.Count == 0) influencingFactors.Add("Normal booking patterns");

            return new AvailabilityPrediction
            {
                RoomId = roomId,
                RoomType = room.RoomType,
                PredictionDate = targetDate,
                AvailabilityProbability = availabilityProbability,
                Confidence = confidence,
                RecommendedAction = GetRecommendedBookingWindow(availabilityProbability, advanceBookingPattern),
                InfluencingFactors = influencingFactors,
                Metrics = new PredictionMetrics
                {
                    AccuracyScore = confidence,
                    DataPointsUsed = roomBookings.Count,
                    LastUpdated = DateTime.Now,
                    ModelVersion = "1.0"
                }
            };
        }

        public async Task<PricingPrediction> PredictPricingTrendsAsync(int roomId, DateTime startDate, DateTime endDate)
        {
            var room = await _roomRepository.GetRoomByIdAsync(roomId);
            if (room == null)
            {
                return new PricingPrediction
                {
                    RoomId = roomId,
                    PredictedPrice = 0,
                    DemandLevel = "Unknown",
                    OptimalBookingPeriod = "Room not found"
                };
            }

            // Get historical bookings for demand analysis
            var historicalBookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate.AddYears(-1), endDate);
            var roomBookings = historicalBookings.Where(b => b.RoomId == roomId && b.IsActive).ToList();

            // Calculate demand multiplier based on booking density
            var demandMultiplier = CalculateDemandMultiplier(roomBookings, startDate, endDate);
            
            // Apply seasonal pricing adjustments
            var seasonalMultiplier = GetSeasonalMultiplier(startDate);
            
            // Calculate predicted price
            var basePrice = room.BasePrice;
            var predictedPrice = basePrice * (decimal)demandMultiplier * seasonalMultiplier;

            // Determine demand level
            var demandLevel = GetDemandLevel(demandMultiplier);
            
            // Generate optimal booking period recommendation
            var optimalBookingPeriod = GetOptimalBookingPeriod(roomBookings, demandMultiplier);

            return new PricingPrediction
            {
                RoomId = roomId,
                RoomType = room.RoomType,
                StartDate = startDate,
                EndDate = endDate,
                BasePrice = basePrice,
                PredictedPrice = predictedPrice,
                DemandMultiplier = demandMultiplier,
                SeasonalMultiplier = seasonalMultiplier,
                DemandLevel = demandLevel,
                OptimalBookingPeriod = optimalBookingPeriod
            };
        }

        public async Task<List<BookingTrend>> AnalyzeBookingTrendsAsync(DateTime startDate, DateTime endDate)
        {
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate);
            var trends = new List<BookingTrend>();

            // Group bookings by month
            var monthlyData = bookings.GroupBy(b => new { b.CheckInDate.Year, b.CheckInDate.Month })
                                    .Select(g => new MonthlyData
                                    {
                                        Date = new DateTime(g.Key.Year, g.Key.Month, 1),
                                        BookingCount = g.Count(),
                                        Revenue = g.Sum(b => b.TotalAmount),
                                        AverageStayLength = g.Average(b => (b.CheckOutDate - b.CheckInDate).Days)
                                    })
                                    .OrderBy(x => x.Date)
                                    .ToList();

            foreach (var month in monthlyData)
            {
                trends.Add(new BookingTrend
                {
                    Period = month.Date.ToString("MMM yyyy"),
                    BookingCount = month.BookingCount,
                    Revenue = month.Revenue,
                    AverageStayLength = month.AverageStayLength,
                    GrowthRate = CalculateGrowthRate(monthlyData, month.Date)
                });
            }

            return trends;
        }

        public async Task<Dictionary<string, double>> GetSeasonalPatternsAsync(string roomType)
        {
            var endDate = DateTime.Today;
            var startDate = endDate.AddYears(-2); // 2 years of data
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate);

            // Filter by room type if specified
            if (!string.IsNullOrEmpty(roomType))
            {
                var rooms = await _roomRepository.GetRoomsByTypeAsync(roomType);
                var roomIds = rooms.Select(r => r.RoomId).ToHashSet();
                bookings = bookings.Where(b => roomIds.Contains(b.RoomId)).ToList();
            }

            // Group by month and calculate patterns
            var monthlyPatterns = bookings.GroupBy(b => b.CheckInDate.Month)
                                        .ToDictionary(g => GetMonthName(g.Key), 
                                                    g => (double)g.Count() / (double)bookings.Count * 12);

            return monthlyPatterns;
        }

        public async Task<List<PeakPeriod>> IdentifyPeakPeriodsAsync(DateTime startDate, DateTime endDate)
        {
            var bookings = await _bookingRepository.GetBookingsByDateRangeAsync(startDate, endDate);
            var peakPeriods = new List<PeakPeriod>();

            // Group bookings by week
            var weeklyData = bookings.GroupBy(b => GetWeekOfYear(b.CheckInDate))
                                   .Select(g => new
                                   {
                                       Week = g.Key,
                                       BookingCount = g.Count(),
                                       Revenue = g.Sum(b => b.TotalAmount),
                                       FirstDate = g.Min(b => b.CheckInDate)
                                   })
                                   .OrderByDescending(x => x.BookingCount)
                                   .ToList();

            var averageBookings = weeklyData.Average(w => w.BookingCount);
            var threshold = averageBookings * 1.5; // 50% above average

            foreach (var week in weeklyData.Where(w => w.BookingCount > threshold).Take(10))
            {
                peakPeriods.Add(new PeakPeriod
                {
                    StartDate = GetMondayOfWeek(week.FirstDate),
                    EndDate = GetMondayOfWeek(week.FirstDate).AddDays(6),
                    BookingCount = week.BookingCount,
                    Revenue = week.Revenue,
                    IntensityLevel = week.BookingCount > averageBookings * 2 ? "High" : "Medium"
                });
            }

            return peakPeriods.OrderBy(p => p.StartDate).ToList();
        }

        #region Private Helper Methods

        private double AnalyzeSeasonalPattern(List<Booking> bookings, DateTime targetDate)
        {
            if (!bookings.Any()) return 0.5; // Default 50% availability if no data

            // Group bookings by month to identify seasonal trends
            var monthlyBookings = bookings.GroupBy(b => b.CheckInDate.Month)
                                        .ToDictionary(g => g.Key, g => g.Count());

            var targetMonth = targetDate.Month;
            var totalBookings = bookings.Count;
            
            if (totalBookings == 0) return 0.5;

            var monthBookings = monthlyBookings.GetValueOrDefault(targetMonth, 0);
            var monthlyAverage = totalBookings / 12.0;
            
            // Higher bookings in a month = lower availability probability
            var seasonalFactor = Math.Max(0, 1 - (monthBookings / (monthlyAverage * 2)));
            return Math.Min(1, seasonalFactor);
        }

        private double AnalyzeDayOfWeekPattern(List<Booking> bookings, DayOfWeek targetDayOfWeek)
        {
            if (!bookings.Any()) return 0.5;

            var dayOfWeekBookings = bookings.GroupBy(b => b.CheckInDate.DayOfWeek)
                                          .ToDictionary(g => g.Key, g => g.Count());

            var totalBookings = bookings.Count;
            var dayBookings = dayOfWeekBookings.GetValueOrDefault(targetDayOfWeek, 0);
            var dailyAverage = totalBookings / 7.0;

            // Higher bookings on this day = lower availability probability
            var dayOfWeekFactor = Math.Max(0, 1 - (dayBookings / (dailyAverage * 2)));
            return Math.Min(1, dayOfWeekFactor);
        }

        private double AnalyzeAdvanceBookingPattern(List<Booking> bookings, DateTime targetDate)
        {
            var daysInAdvance = (targetDate - DateTime.Today).Days;
            
            if (daysInAdvance < 0) return 0; // Past dates have no availability
            
            // Analyze how far in advance bookings are typically made
            var advanceBookingDays = bookings.Where(b => b.CreatedDate < b.CheckInDate)
                                           .Select(b => (b.CheckInDate - b.CreatedDate).Days)
                                           .ToList();

            if (!advanceBookingDays.Any()) return 0.5;

            var averageAdvanceBooking = advanceBookingDays.Average();
            
            // If target date is well within typical booking window, lower availability
            if (daysInAdvance <= averageAdvanceBooking)
            {
                return Math.Max(0.2, 1 - (daysInAdvance / averageAdvanceBooking));
            }
            
            // If target date is far in advance, higher availability
            return Math.Min(1, 0.8 + (daysInAdvance - averageAdvanceBooking) / averageAdvanceBooking * 0.2);
        }

        private double CalculatePredictionConfidence(int dataPoints, int daysAnalyzed)
        {
            if (dataPoints == 0) return 0.1;
            
            // Confidence increases with more data points
            var dataConfidence = Math.Min(1, dataPoints / 50.0); // 50+ bookings = high confidence
            
            // Confidence increases with longer analysis period
            var timeConfidence = Math.Min(1, daysAnalyzed / 365.0); // 1+ years = high confidence
            
            return (dataConfidence + timeConfidence) / 2;
        }

        private string GetRecommendedBookingWindow(double availabilityProbability, double advanceBookingFactor)
        {
            if (availabilityProbability > 0.8)
                return "Book anytime - high availability expected";
            else if (availabilityProbability > 0.6)
                return "Book within 2-4 weeks for best availability";
            else if (availabilityProbability > 0.4)
                return "Book as soon as possible - limited availability expected";
            else
                return "Very limited availability - consider alternative dates";
        }

        private decimal GetSeasonalMultiplier(DateTime date)
        {
            var month = date.Month;
            return month switch
            {
                6 or 7 or 8 => 1.3m, // Summer: 30% increase
                12 or 1 or 2 => 1.2m, // Winter holidays: 20% increase
                3 or 4 or 5 => 1.1m, // Spring: 10% increase
                _ => 1.0m // Fall: base price
            };
        }

        private double CalculateDemandMultiplier(List<Booking> bookings, DateTime startDate, DateTime endDate)
        {
            if (!bookings.Any()) return 1.0;

            var daysInPeriod = (endDate - startDate).Days;
            var bookingsInPeriod = bookings.Count(b => b.CheckInDate >= startDate && b.CheckInDate <= endDate);
            
            // Calculate booking density (bookings per day)
            var density = (double)bookingsInPeriod / Math.Max(1, daysInPeriod);
            
            // Convert density to multiplier (more bookings = higher prices)
            return Math.Max(0.8, Math.Min(2.0, 1.0 + density * 0.1));
        }

        private string GetDemandLevel(double demandMultiplier)
        {
            return demandMultiplier switch
            {
                >= 1.5 => "Very High",
                >= 1.3 => "High", 
                >= 1.1 => "Medium",
                >= 0.9 => "Low",
                _ => "Very Low"
            };
        }

        private string GetOptimalBookingPeriod(List<Booking> bookings, double demandMultiplier)
        {
            if (demandMultiplier >= 1.5)
                return "Book 6-8 weeks in advance for best rates";
            else if (demandMultiplier >= 1.3)
                return "Book 4-6 weeks in advance";
            else if (demandMultiplier >= 1.1)
                return "Book 2-4 weeks in advance";
            else
                return "Book 1-2 weeks in advance for good rates";
        }

        private double CalculateGrowthRate(List<MonthlyData> monthlyData, DateTime currentMonth)
        {
            var previousMonth = monthlyData.FirstOrDefault(m => m.Date == currentMonth.AddMonths(-1));
            var current = monthlyData.FirstOrDefault(m => m.Date == currentMonth);
            
            if (previousMonth == null || current == null) return 0;
            
            if (previousMonth.BookingCount == 0) return 0;
            
            return ((double)(current.BookingCount - previousMonth.BookingCount) / (double)previousMonth.BookingCount) * 100;
        }

        private string GetMonthName(int month)
        {
            return new DateTime(2023, month, 1).ToString("MMM");
        }

        private int GetWeekOfYear(DateTime date)
        {
            var calendar = System.Globalization.CultureInfo.CurrentCulture.Calendar;
            return calendar.GetWeekOfYear(date, System.Globalization.CalendarWeekRule.FirstDay, System.DayOfWeek.Monday);
        }

        private DateTime GetMondayOfWeek(DateTime date)
        {
            var daysFromMonday = (int)date.DayOfWeek - 1;
            if (daysFromMonday < 0) daysFromMonday += 7;
            return date.AddDays(-daysFromMonday);
        }

        #endregion
    }

    #region Prediction Models

    public class MonthlyData
    {
        public DateTime Date { get; set; }
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
        public double AverageStayLength { get; set; }
    }



    public class PricingPrediction
    {
        public int RoomId { get; set; }
        public string RoomType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal BasePrice { get; set; }
        public decimal PredictedPrice { get; set; }
        public double DemandMultiplier { get; set; }
        public decimal SeasonalMultiplier { get; set; }
        public string DemandLevel { get; set; } = string.Empty;
        public string OptimalBookingPeriod { get; set; } = string.Empty;
    }

    public class BookingTrend
    {
        public string Period { get; set; } = string.Empty;
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
        public double AverageStayLength { get; set; }
        public double GrowthRate { get; set; }
    }

    public class PeakPeriod
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int BookingCount { get; set; }
        public decimal Revenue { get; set; }
        public string IntensityLevel { get; set; } = string.Empty;
    }

    #endregion
} 