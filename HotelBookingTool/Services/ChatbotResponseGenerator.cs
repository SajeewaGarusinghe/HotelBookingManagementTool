using HotelBookingTool.Models;
using System.Linq;

namespace HotelBookingTool.Services
{
    public class ChatbotResponseGenerator : IChatbotResponseGenerator
    {
        private readonly Random _random = new Random();

        public string GenerateAvailabilityResponse(AvailabilityPrediction prediction, UserIntent intent)
        {
            var roomType = intent.RoomType ?? "rooms";
            var date = intent.TargetDate?.ToString("MMMM dd, yyyy") ?? "the specified date";
            var availabilityPercent = (prediction.AvailabilityProbability * 100).ToString("F0");
            var confidence = (prediction.Confidence * 100).ToString("F0");

            var responses = new[]
            {
                $"Based on historical booking patterns, {roomType} have a {availabilityPercent}% predicted availability for {date}.",
                $"Looking at past trends, I predict {availabilityPercent}% availability for {roomType} on {date}.",
                $"My analysis suggests {availabilityPercent}% availability for {roomType} around {date}."
            };

            var baseResponse = responses[_random.Next(responses.Length)];

            // Add confidence information
            var confidenceText = GenerateConfidenceText(prediction.Confidence);

            // Add recommendations
            var recommendations = GenerateRecommendations(prediction);

            // Add influencing factors
            var factors = "";
            if (prediction.InfluencingFactors.Any())
            {
                factors = $"\n\nKey factors affecting availability:\n• {string.Join("\n• ", prediction.InfluencingFactors)}";
            }

            return $"{baseResponse}\n\n{confidenceText}{recommendations}{factors}";
        }

        public string GeneratePricingResponse(List<PricingTrend> trends, UserIntent intent)
        {
            if (!trends.Any())
                return "I don't have enough pricing data to make a prediction for the specified period.";

            var roomType = intent.RoomType ?? "rooms";
            var averagePrice = trends.Average(t => t.PredictedPrice);
            var basePrice = trends.First().BasePrice;
            var priceChange = ((averagePrice - basePrice) / basePrice * 100);
            var direction = averagePrice > basePrice ? "increase" : "decrease";

            var response = $"For {roomType}, I predict an average price of £{averagePrice:F2} ";

            if (intent.DateRange != null)
            {
                response += $"from {intent.DateRange.StartDate:MMM dd} to {intent.DateRange.EndDate:MMM dd}";
            }
            else if (intent.TargetDate.HasValue)
            {
                response += $"around {intent.TargetDate.Value:MMM dd}";
            }

            response += $", representing a {Math.Abs(priceChange):F1}% {direction} from the base price of £{basePrice:F2}.";

            // Add trend analysis
            var trendAnalysis = AnalyzePricingTrends(trends);
            response += $"\n\n{trendAnalysis}";

            // Add booking recommendations
            var bestDates = FindBestValueDates(trends);
            if (bestDates.Any())
            {
                response += $"\n\nBest value dates: {string.Join(", ", bestDates.Select(d => d.ToString("MMM dd")))}";
            }

            return response;
        }

        public string GenerateRecommendationResponse(UserIntent intent, List<AvailabilityPrediction> predictions, List<PricingTrend> pricingTrends)
        {
            if (!predictions.Any())
                return "I don't have enough data to make recommendations for the specified criteria.";

            var recommendations = new List<string>();

            // Analyze availability
            var bestAvailability = predictions.OrderByDescending(p => p.AvailabilityProbability).First();
            recommendations.Add($"Highest availability: {bestAvailability.RoomType} rooms on {bestAvailability.PredictionDate:MMM dd} ({bestAvailability.AvailabilityProbability * 100:F0}%)");

            // Analyze pricing
            if (pricingTrends.Any())
            {
                var bestPrice = pricingTrends.OrderBy(t => t.PredictedPrice).First();
                recommendations.Add($"Best pricing: £{bestPrice.PredictedPrice:F2} on {bestPrice.Date:MMM dd}");
            }

            // Generate overall recommendation
            var overallRecommendation = GenerateOverallRecommendation(predictions, pricingTrends);

            return $"Based on my analysis, here are my recommendations:\n\n• {string.Join("\n• ", recommendations)}\n\n{overallRecommendation}";
        }

        public string GenerateTrendAnalysisResponse(SeasonalTrends trends, UserIntent intent)
        {
            var roomType = intent.RoomType ?? "all room types";

            var response = $"Here's the seasonal trend analysis for {roomType}:\n\n";

            // Peak and low months
            response += $"• Peak season: {GetMonthName(trends.PeakMonth)} ({trends.MonthlyOccupancy.GetValueOrDefault(trends.PeakMonth, 0) * 100:F1}% occupancy)\n";
            response += $"• Low season: {GetMonthName(trends.LowMonth)} ({trends.MonthlyOccupancy.GetValueOrDefault(trends.LowMonth, 0) * 100:F1}% occupancy)\n\n";

            // Weekend vs weekday comparison
            response += $"Weekend vs Weekday patterns:\n";
            response += $"• Weekend occupancy: {trends.WeekendOccupancy * 100:F1}%\n";
            response += $"• Weekday occupancy: {trends.WeekdayOccupancy * 100:F1}%\n\n";

            // Day of week insights
            if (trends.DayOfWeekOccupancy.Any())
            {
                var bestDay = trends.DayOfWeekOccupancy.OrderBy(kvp => kvp.Value).First();
                var busiestDay = trends.DayOfWeekOccupancy.OrderByDescending(kvp => kvp.Value).First();

                response += $"Best availability: {bestDay.Key} ({bestDay.Value * 100:F1}% occupancy)\n";
                response += $"Highest demand: {busiestDay.Key} ({busiestDay.Value * 100:F1}% occupancy)";
            }

            return response;
        }

        private string GenerateConfidenceText(double confidence)
        {
            if (confidence > 0.8)
                return "I'm highly confident in this prediction based on extensive historical data.";
            else if (confidence > 0.6)
                return "I have good confidence in this prediction, though some uncertainty remains.";
            else if (confidence > 0.4)
                return "This prediction has moderate confidence - consider it as a general guide.";
            else
                return "This prediction has low confidence due to limited historical data.";
        }

        private string GenerateRecommendations(AvailabilityPrediction prediction)
        {
            var recommendations = new List<string>();

            if (prediction.AvailabilityProbability > 0.7)
                recommendations.Add("Good availability expected - you can book with confidence");
            else if (prediction.AvailabilityProbability > 0.4)
                recommendations.Add("Moderate availability - consider booking soon");
            else
                recommendations.Add("Low availability predicted - book immediately or consider alternative dates");

            if (prediction.Confidence < 0.5)
                recommendations.Add("Consider checking closer to your travel date for updated availability");

            return recommendations.Any() ? $"\nRecommendations:\n• {string.Join("\n• ", recommendations)}" : "";
        }

        private string AnalyzePricingTrends(List<PricingTrend> trends)
        {
            var increasingDays = trends.Count(t => t.TrendDirection == "Increasing");
            var decreasingDays = trends.Count(t => t.TrendDirection == "Decreasing");
            var stableDays = trends.Count(t => t.TrendDirection == "Stable");

            var totalDays = trends.Count;

            if (increasingDays > totalDays * 0.6)
                return "Prices are generally trending upward during this period.";
            else if (decreasingDays > totalDays * 0.6)
                return "Prices are generally trending downward during this period.";
            else
                return "Prices are expected to remain relatively stable during this period.";
        }

        private List<DateTime> FindBestValueDates(List<PricingTrend> trends)
        {
            if (!trends.Any()) return new List<DateTime>();

            var minPrice = trends.Min(t => t.PredictedPrice);
            var threshold = minPrice * 1.1m; // Within 10% of minimum price

            return trends.Where(t => t.PredictedPrice <= threshold)
                        .Select(t => t.Date)
                        .OrderBy(d => d)
                        .Take(3)
                        .ToList();
        }

        private string GenerateOverallRecommendation(List<AvailabilityPrediction> predictions, List<PricingTrend> pricingTrends)
        {
            if (!predictions.Any())
                return "Overall recommendation: Consider flexible dates for best value";

            // Find optimal balance between availability and price
            var recommendations = new List<(DateTime Date, double Score)>();

            foreach (var prediction in predictions)
            {
                var priceForDate = pricingTrends.FirstOrDefault(t => t.Date.Date == prediction.PredictionDate.Date);
                if (priceForDate != null)
                {
                    // Higher score is better (high availability, low price)
                    var value = prediction.AvailabilityProbability * (1.0 / ((double)priceForDate.PredictedPrice / 100.0));
                    recommendations.Add((prediction.PredictionDate, value));
                }
                else
                {
                    // If no price data, use availability only
                    recommendations.Add((prediction.PredictionDate, prediction.AvailabilityProbability));
                }
            }

            if (recommendations.Any())
            {
                var bestDate = recommendations.OrderByDescending(r => r.Score).First();
                return $"Overall recommendation: {bestDate.Date:MMM dd} offers the best balance of availability and value";
            }

            return "Overall recommendation: Consider flexible dates for best value";
        }

        private string GetMonthName(int month)
        {
            try
            {
                return new DateTime(2024, month, 1).ToString("MMMM");
            }
            catch
            {
                return "Unknown";
            }
        }
    }
} 