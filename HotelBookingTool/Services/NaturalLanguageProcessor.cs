using HotelBookingTool.Models;
using System.Text.RegularExpressions;
using System.Linq;

namespace HotelBookingTool.Services
{
    public class NaturalLanguageProcessor : INaturalLanguageProcessor
    {
        private readonly Dictionary<string, QueryType> _intentKeywords;
        private readonly Dictionary<string, string> _roomTypeKeywords;

        public NaturalLanguageProcessor()
        {
            _intentKeywords = new Dictionary<string, QueryType>
            {
                { "availability", QueryType.AvailabilityPrediction },
                { "available", QueryType.AvailabilityPrediction },
                { "free", QueryType.AvailabilityPrediction },
                { "book", QueryType.AvailabilityPrediction },
                { "vacant", QueryType.AvailabilityPrediction },
                { "price", QueryType.PricingTrends },
                { "cost", QueryType.PricingTrends },
                { "pricing", QueryType.PricingTrends },
                { "rate", QueryType.PricingTrends },
                { "expensive", QueryType.PricingTrends },
                { "cheap", QueryType.PricingTrends },
                { "recommend", QueryType.BookingRecommendation },
                { "suggest", QueryType.BookingRecommendation },
                { "best", QueryType.BookingRecommendation },
                { "optimal", QueryType.BookingRecommendation },
                { "advice", QueryType.BookingRecommendation },
                { "trend", QueryType.TrendAnalysis },
                { "pattern", QueryType.TrendAnalysis },
                { "forecast", QueryType.TrendAnalysis },
                { "analyze", QueryType.TrendAnalysis },
                { "analysis", QueryType.TrendAnalysis },
                { "compare", QueryType.RoomComparison },
                { "comparison", QueryType.RoomComparison },
                { "versus", QueryType.RoomComparison },
                { "difference", QueryType.RoomComparison },
                { "help", QueryType.BookingHelp },
                { "how", QueryType.BookingHelp },
                { "what", QueryType.General },
                { "when", QueryType.General }
            };

            _roomTypeKeywords = new Dictionary<string, string>
            {
                { "standard", "Standard" },
                { "basic", "Standard" },
                { "regular", "Standard" },
                { "normal", "Standard" },
                { "deluxe", "Deluxe" },
                { "premium", "Deluxe" },
                { "luxury", "Deluxe" },
                { "superior", "Deluxe" },
                { "suite", "Suite" },
                { "executive", "Suite" },
                { "presidential", "Suite" },
                { "penthouse", "Suite" }
            };
        }

        public UserIntent ParseQuery(string query)
        {
            var intent = new UserIntent();
            var normalizedQuery = query.ToLower().Trim();

            // Extract intent
            intent.Type = ExtractIntent(normalizedQuery);

            // Extract room type
            intent.RoomType = ExtractRoomType(normalizedQuery);

            // Extract date information
            intent.TargetDate = ExtractDate(normalizedQuery);
            intent.DateRange = ExtractDateRange(normalizedQuery);

            // Extract specific requirements
            intent.SpecificRequirements = ExtractRequirements(normalizedQuery);

            // Calculate confidence
            intent.Confidence = CalculateParsingConfidence(normalizedQuery, intent);

            return intent;
        }

        private QueryType ExtractIntent(string query)
        {
            // Check for multiple intents and prioritize
            var foundIntents = new List<QueryType>();

            foreach (var keyword in _intentKeywords)
            {
                if (query.Contains(keyword.Key))
                {
                    foundIntents.Add(keyword.Value);
                }
            }

            // If multiple intents found, prioritize based on specificity
            if (foundIntents.Contains(QueryType.BookingRecommendation))
                return QueryType.BookingRecommendation;
            if (foundIntents.Contains(QueryType.AvailabilityPrediction))
                return QueryType.AvailabilityPrediction;
            if (foundIntents.Contains(QueryType.PricingTrends))
                return QueryType.PricingTrends;
            if (foundIntents.Contains(QueryType.TrendAnalysis))
                return QueryType.TrendAnalysis;
            if (foundIntents.Contains(QueryType.RoomComparison))
                return QueryType.RoomComparison;
            if (foundIntents.Contains(QueryType.BookingHelp))
                return QueryType.BookingHelp;

            return foundIntents.FirstOrDefault(QueryType.General);
        }

        private string? ExtractRoomType(string query)
        {
            foreach (var keyword in _roomTypeKeywords)
            {
                if (query.Contains(keyword.Key))
                {
                    return keyword.Value;
                }
            }

            return null;
        }

        private DateTime? ExtractDate(string query)
        {
            // Try specific day references first
            if (query.Contains("tomorrow"))
                return DateTime.Today.AddDays(1);
            if (query.Contains("today"))
                return DateTime.Today;
            if (query.Contains("next week"))
                return DateTime.Today.AddDays(7);
            if (query.Contains("next month"))
                return DateTime.Today.AddMonths(1);
            if (query.Contains("this weekend"))
                return GetNextWeekend();
            if (query.Contains("next weekend"))
                return GetNextWeekend().AddDays(7);

            // Try to extract specific day names
            var dayPattern = @"\b(monday|tuesday|wednesday|thursday|friday|saturday|sunday)\b";
            var dayMatch = Regex.Match(query, dayPattern, RegexOptions.IgnoreCase);
            if (dayMatch.Success)
            {
                if (Enum.TryParse<DayOfWeek>(dayMatch.Value, true, out var dayOfWeek))
                {
                    return GetNextOccurrenceOfDay(dayOfWeek);
                }
            }

            // Try to extract month names
            var monthPattern = @"\b(january|february|march|april|may|june|july|august|september|october|november|december)\b";
            var monthMatch = Regex.Match(query, monthPattern, RegexOptions.IgnoreCase);
            if (monthMatch.Success)
            {
                var monthNames = new[]
                {
                    "january", "february", "march", "april", "may", "june",
                    "july", "august", "september", "october", "november", "december"
                };
                var monthIndex = Array.IndexOf(monthNames, monthMatch.Value.ToLower()) + 1;
                var year = DateTime.Today.Year;
                if (monthIndex < DateTime.Today.Month)
                    year++; // Next year if month has passed

                return new DateTime(year, monthIndex, 1);
            }

            // Try to parse actual date formats
            var datePatterns = new[]
            {
                @"\d{1,2}\/\d{1,2}\/\d{4}",
                @"\d{1,2}-\d{1,2}-\d{4}",
                @"\d{1,2}\.\d{1,2}\.\d{4}"
            };

            foreach (var pattern in datePatterns)
            {
                var matches = Regex.Matches(query, pattern);
                foreach (Match match in matches)
                {
                    if (DateTime.TryParse(match.Value, out DateTime date))
                        return date;
                }
            }

            return null;
        }

        private DateRange? ExtractDateRange(string query)
        {
            if (query.Contains("next week"))
            {
                var startDate = DateTime.Today.AddDays(7);
                return new DateRange { StartDate = startDate, EndDate = startDate.AddDays(6) };
            }

            if (query.Contains("this week"))
            {
                var startDate = DateTime.Today;
                return new DateRange { StartDate = startDate, EndDate = startDate.AddDays(6) };
            }

            if (query.Contains("next month"))
            {
                var startDate = DateTime.Today.AddMonths(1);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                return new DateRange { StartDate = startDate, EndDate = endDate };
            }

            if (query.Contains("this month"))
            {
                var startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                return new DateRange { StartDate = startDate, EndDate = endDate };
            }

            // Look for date range patterns like "from X to Y" or "between X and Y"
            var rangePattern = @"(from|between)\s+([^t]+?)\s+(to|and)\s+(.+?)(?:\s|$)";
            var rangeMatch = Regex.Match(query, rangePattern, RegexOptions.IgnoreCase);
            if (rangeMatch.Success)
            {
                var startDateStr = rangeMatch.Groups[2].Value.Trim();
                var endDateStr = rangeMatch.Groups[4].Value.Trim();

                var startIntent = new UserIntent();
                var endIntent = new UserIntent();

                var startDate = ExtractDate(startDateStr);
                var endDate = ExtractDate(endDateStr);

                if (startDate.HasValue && endDate.HasValue)
                {
                    return new DateRange { StartDate = startDate.Value, EndDate = endDate.Value };
                }
            }

            return null;
        }

        private DateTime GetNextWeekend()
        {
            var today = DateTime.Today;
            var daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
            if (daysUntilSaturday == 0 && today.DayOfWeek != DayOfWeek.Saturday)
                daysUntilSaturday = 7;
            return today.AddDays(daysUntilSaturday);
        }

        private DateTime GetNextOccurrenceOfDay(DayOfWeek dayOfWeek)
        {
            var today = DateTime.Today;
            var daysUntilTargetDay = ((int)dayOfWeek - (int)today.DayOfWeek + 7) % 7;
            if (daysUntilTargetDay == 0)
                daysUntilTargetDay = 7; // Next week if it's the same day
            return today.AddDays(daysUntilTargetDay);
        }

        private List<string> ExtractRequirements(string query)
        {
            var requirements = new List<string>();

            var requirementKeywords = new Dictionary<string, string>
            {
                { "family", "Family-friendly" },
                { "kids", "Family-friendly" },
                { "children", "Family-friendly" },
                { "business", "Business amenities" },
                { "work", "Business amenities" },
                { "meeting", "Business amenities" },
                { "wifi", "WiFi required" },
                { "internet", "WiFi required" },
                { "parking", "Parking needed" },
                { "car", "Parking needed" },
                { "pool", "Pool access" },
                { "swimming", "Pool access" },
                { "gym", "Gym access" },
                { "fitness", "Gym access" },
                { "workout", "Gym access" },
                { "spa", "Spa services" },
                { "massage", "Spa services" },
                { "restaurant", "Restaurant access" },
                { "dining", "Restaurant access" },
                { "breakfast", "Breakfast included" },
                { "meal", "Meal services" },
                { "quiet", "Quiet environment" },
                { "peaceful", "Quiet environment" },
                { "view", "Room with view" },
                { "balcony", "Balcony/Terrace" },
                { "terrace", "Balcony/Terrace" }
            };

            foreach (var keyword in requirementKeywords)
            {
                if (query.Contains(keyword.Key))
                {
                    if (!requirements.Contains(keyword.Value))
                        requirements.Add(keyword.Value);
                }
            }

            return requirements;
        }

        private double CalculateParsingConfidence(string query, UserIntent intent)
        {
            var confidence = 0.0;

            // Base confidence from intent recognition
            if (intent.Type != QueryType.General)
                confidence += 0.3;

            // Room type recognition
            if (!string.IsNullOrEmpty(intent.RoomType))
                confidence += 0.2;

            // Date recognition
            if (intent.TargetDate.HasValue || intent.DateRange != null)
                confidence += 0.3;

            // Requirements recognition
            if (intent.SpecificRequirements.Any())
                confidence += 0.1;

            // Query length and structure (optimal length is between 3-15 words)
            var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
            if (words >= 3 && words <= 15)
                confidence += 0.1;

            return Math.Min(1.0, confidence);
        }
    }
} 