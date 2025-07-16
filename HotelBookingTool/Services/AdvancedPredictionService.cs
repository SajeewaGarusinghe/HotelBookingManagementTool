using HotelBookingTool.Data;
using HotelBookingTool.Models;
using System.Linq;

namespace HotelBookingTool.Services
{
    public class AdvancedPredictionService : IAdvancedPredictionService
    {
        private readonly IPatternAnalysisService _patternAnalysis;
        private readonly IBookingRepository _bookingRepository;
        private readonly IRoomRepository _roomRepository;

        public AdvancedPredictionService(
            IPatternAnalysisService patternAnalysis,
            IBookingRepository bookingRepository,
            IRoomRepository roomRepository)
        {
            _patternAnalysis = patternAnalysis;
            _bookingRepository = bookingRepository;
            _roomRepository = roomRepository;
        }

        public async Task<AvailabilityPrediction> PredictAvailabilityAsync(int roomId, DateTime targetDate, int analysisWindowDays = 90)
        {
            var room = await _roomRepository.GetRoomByIdAsync(roomId);
            if (room == null)
            {
                throw new ArgumentException($"Room with ID {roomId} not found");
            }

            // Get historical patterns
            var startAnalysis = targetDate.AddDays(-analysisWindowDays);
            var patterns = await _patternAnalysis.AnalyzeHistoricalPatternsAsync(startAnalysis, DateTime.Today, roomId);

            // Calculate similarity scores for different factors
            var dayOfWeekScore = CalculateDayOfWeekSimilarity(patterns, targetDate);
            var seasonalScore = CalculateSeasonalSimilarity(patterns, targetDate);
            var trendScore = CalculateTrendSimilarity(patterns, targetDate);

            // Combine scores with weights
            var combinedScore = (dayOfWeekScore * 0.4) + (seasonalScore * 0.4) + (trendScore * 0.2);

            // Calculate confidence based on data quality
            var confidence = CalculateConfidence(patterns, targetDate);

            // Generate recommendations
            var recommendations = GenerateRecommendations(combinedScore, confidence, targetDate);

            // Identify influencing factors
            var influencingFactors = IdentifyInfluencingFactors(patterns, targetDate);

            return new AvailabilityPrediction
            {
                RoomId = roomId,
                RoomType = room.RoomType,
                PredictionDate = targetDate,
                AvailabilityProbability = combinedScore,
                Confidence = confidence,
                RecommendedAction = recommendations,
                InfluencingFactors = influencingFactors,
                Metrics = new PredictionMetrics
                {
                    AccuracyScore = confidence,
                    DataPointsUsed = patterns.Count,
                    LastUpdated = DateTime.Now,
                    ModelVersion = "1.0"
                }
            };
        }

        public async Task<List<PricingTrend>> PredictPricingTrendsAsync(int roomId, DateTime startDate, DateTime endDate)
        {
            var room = await _roomRepository.GetRoomByIdAsync(roomId);
            if (room == null)
            {
                throw new ArgumentException($"Room with ID {roomId} not found");
            }

            var patterns = await _patternAnalysis.AnalyzeHistoricalPatternsAsync(
                startDate.AddDays(-90), DateTime.Today, roomId);

            var trends = new List<PricingTrend>();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var demandScore = await CalculateDemandScore(patterns, date);
                var basePrice = room.BasePrice;
                var predictedPrice = basePrice * (decimal)demandScore;

                var trend = new PricingTrend
                {
                    Date = date,
                    PredictedPrice = predictedPrice,
                    BasePrice = basePrice,
                    DemandMultiplier = demandScore,
                    TrendDirection = GetTrendDirection(predictedPrice, basePrice),
                    PriceFactors = GetPriceFactors(date, demandScore)
                };

                trends.Add(trend);
            }

            return trends;
        }

        private double CalculateDayOfWeekSimilarity(List<BookingPattern> patterns, DateTime targetDate)
        {
            var sameDayPatterns = patterns.Where(p => p.DayOfWeek == targetDate.DayOfWeek).ToList();

            if (!sameDayPatterns.Any()) return 0.5; // Default if no data

            var availableCount = sameDayPatterns.Count(p => !p.IsBooked);
            return availableCount / (double)sameDayPatterns.Count;
        }

        private double CalculateSeasonalSimilarity(List<BookingPattern> patterns, DateTime targetDate)
        {
            var sameMonthPatterns = patterns.Where(p => p.Month == targetDate.Month).ToList();

            if (!sameMonthPatterns.Any()) return 0.5;

            var availableCount = sameMonthPatterns.Count(p => !p.IsBooked);
            return availableCount / (double)sameMonthPatterns.Count;
        }

        private double CalculateTrendSimilarity(List<BookingPattern> patterns, DateTime targetDate)
        {
            // Calculate recent trend (last 30 days)
            var recentPatterns = patterns.Where(p => p.Date >= DateTime.Today.AddDays(-30)).ToList();

            if (!recentPatterns.Any()) return 0.5;

            var availableCount = recentPatterns.Count(p => !p.IsBooked);
            return availableCount / (double)recentPatterns.Count;
        }

        private double CalculateConfidence(List<BookingPattern> patterns, DateTime targetDate)
        {
            var dataPoints = patterns.Count;
            var baseConfidence = Math.Min(1.0, dataPoints / 100.0); // More data = higher confidence

            // Adjust confidence based on how recent the data is
            var averageAge = patterns.Count > 0 ? patterns.Average(p => (DateTime.Today - p.Date).TotalDays) : 365;
            var recencyFactor = Math.Max(0.1, 1.0 - (averageAge / 365.0));

            return baseConfidence * recencyFactor;
        }

        private string GenerateRecommendations(double availabilityScore, double confidence, DateTime targetDate)
        {
            var recommendations = new List<string>();

            if (availabilityScore > 0.7)
                recommendations.Add("Good availability expected - you can book with confidence");
            else if (availabilityScore > 0.4)
                recommendations.Add("Moderate availability - consider booking soon");
            else
                recommendations.Add("Low availability predicted - book immediately or consider alternative dates");

            if (confidence < 0.5)
                recommendations.Add("Consider checking closer to your travel date for updated availability");

            return string.Join(". ", recommendations);
        }

        private List<string> IdentifyInfluencingFactors(List<BookingPattern> patterns, DateTime targetDate)
        {
            var factors = new List<string>();

            if (targetDate.DayOfWeek == DayOfWeek.Saturday || targetDate.DayOfWeek == DayOfWeek.Sunday)
                factors.Add("Weekend demand typically higher");

            if (IsHoliday(targetDate))
                factors.Add("Holiday period affects availability");

            var monthlyPatterns = patterns.Where(p => p.Month == targetDate.Month).ToList();
            if (monthlyPatterns.Any())
            {
                var monthlyOccupancy = monthlyPatterns.Count(p => p.IsBooked) / (double)monthlyPatterns.Count;

                if (monthlyOccupancy > 0.7)
                    factors.Add("High seasonal demand period");
                else if (monthlyOccupancy < 0.3)
                    factors.Add("Low seasonal demand period");
            }

            return factors;
        }

        private async Task<double> CalculateDemandScore(List<BookingPattern> patterns, DateTime date)
        {
            var baseDemand = 1.0;

            // Day of week factor
            var dayOfWeekPatterns = patterns.Where(p => p.DayOfWeek == date.DayOfWeek).ToList();
            var dayOfWeekDemand = dayOfWeekPatterns.Any() ?
                dayOfWeekPatterns.Average(p => p.IsBooked ? 1.3 : 0.8) : 1.0;

            // Seasonal factor
            var seasonalPatterns = patterns.Where(p => p.Month == date.Month).ToList();
            var seasonalDemand = seasonalPatterns.Any() ?
                seasonalPatterns.Average(p => p.IsBooked ? 1.2 : 0.9) : 1.0;

            // Weekend premium
            var weekendFactor = (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday) ? 1.2 : 1.0;

            // Holiday premium
            var holidayFactor = IsHoliday(date) ? 1.3 : 1.0;

            return baseDemand * dayOfWeekDemand * seasonalDemand * weekendFactor * holidayFactor;
        }

        private string GetTrendDirection(decimal predictedPrice, decimal basePrice)
        {
            var ratio = predictedPrice / basePrice;
            if (ratio > 1.1m) return "Increasing";
            if (ratio < 0.9m) return "Decreasing";
            return "Stable";
        }

        private List<string> GetPriceFactors(DateTime date, double demandScore)
        {
            var factors = new List<string>();

            if (demandScore > 1.2)
                factors.Add("High demand period");
            else if (demandScore < 0.8)
                factors.Add("Low demand period");

            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                factors.Add("Weekend premium");

            if (IsHoliday(date))
                factors.Add("Holiday premium");

            return factors;
        }

        private bool IsHoliday(DateTime date)
        {
            // Simple holiday detection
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
    }
} 