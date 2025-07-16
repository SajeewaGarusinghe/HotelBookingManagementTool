using HotelBookingTool.Models;
using System.Linq;

namespace HotelBookingTool.Services
{
    public class ChatbotService : IChatbotService
    {
        private readonly INaturalLanguageProcessor _nlpProcessor;
        private readonly IAdvancedPredictionService _predictionService;
        private readonly IPatternAnalysisService _patternAnalysis;
        private readonly IChatbotResponseGenerator _responseGenerator;
        private readonly IRoomService _roomService;

        public ChatbotService(
            INaturalLanguageProcessor nlpProcessor,
            IAdvancedPredictionService predictionService,
            IPatternAnalysisService patternAnalysis,
            IChatbotResponseGenerator responseGenerator,
            IRoomService roomService)
        {
            _nlpProcessor = nlpProcessor;
            _predictionService = predictionService;
            _patternAnalysis = patternAnalysis;
            _responseGenerator = responseGenerator;
            _roomService = roomService;
        }

        public async Task<ChatbotResponse> ProcessQueryAsync(string userQuery)
        {
            try
            {
                // Parse user intent
                var intent = _nlpProcessor.ParseQuery(userQuery);
                intent.OriginalQuery = userQuery;

                // Process based on intent type
                var response = await ProcessByIntentType(intent);

                // Add quick replies and insights
                response.QuickReplies = GenerateQuickReplies(intent);
                response.Insights = await GenerateActionableInsights(intent);
                response.ConfidenceScore = intent.Confidence;
                response.Timestamp = DateTime.Now;

                return response;
            }
            catch (Exception ex)
            {
                return new ChatbotResponse
                {
                    Message = "I apologize, but I encountered an error processing your request. Please try rephrasing your question or contact support if the issue persists.",
                    ConfidenceScore = 0.0,
                    Timestamp = DateTime.Now
                };
            }
        }

        private async Task<ChatbotResponse> ProcessByIntentType(UserIntent intent)
        {
            return intent.Type switch
            {
                QueryType.AvailabilityPrediction => await ProcessAvailabilityQuery(intent),
                QueryType.PricingTrends => await ProcessPricingQuery(intent),
                QueryType.BookingRecommendation => await ProcessRecommendationQuery(intent),
                QueryType.TrendAnalysis => await ProcessTrendAnalysisQuery(intent),
                QueryType.RoomComparison => await ProcessRoomComparisonQuery(intent),
                QueryType.BookingHelp => await ProcessBookingHelpQuery(intent),
                _ => await ProcessGeneralQuery(intent)
            };
        }

        private async Task<ChatbotResponse> ProcessAvailabilityQuery(UserIntent intent)
        {
            var targetDate = intent.TargetDate ?? DateTime.Today.AddDays(7);
            var rooms = await _roomService.GetAllRoomsAsync();

            if (!string.IsNullOrEmpty(intent.RoomType))
            {
                rooms = rooms.Where(r => r.RoomType.Contains(intent.RoomType, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (rooms.Any())
            {
                var room = rooms.First();
                try
                {
                    var prediction = await _predictionService.PredictAvailabilityAsync(room.RoomId, targetDate);
                    var message = _responseGenerator.GenerateAvailabilityResponse(prediction, intent);

                    return new ChatbotResponse { Message = message };
                }
                catch (Exception)
                {
                    return new ChatbotResponse
                    {
                        Message = $"I can analyze availability for {intent.RoomType ?? "rooms"} but don't have enough historical data yet. Please check our availability search for real-time information."
                    };
                }
            }

            return new ChatbotResponse
            {
                Message = "I couldn't find any rooms matching your criteria. Would you like to see all available room types?"
            };
        }

        private async Task<ChatbotResponse> ProcessPricingQuery(UserIntent intent)
        {
            var startDate = intent.DateRange?.StartDate ?? intent.TargetDate ?? DateTime.Today.AddDays(1);
            var endDate = intent.DateRange?.EndDate ?? startDate.AddDays(7);

            var rooms = await _roomService.GetAllRoomsAsync();

            if (!string.IsNullOrEmpty(intent.RoomType))
            {
                rooms = rooms.Where(r => r.RoomType.Contains(intent.RoomType, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (rooms.Any())
            {
                var room = rooms.First();
                try
                {
                    var trends = await _predictionService.PredictPricingTrendsAsync(room.RoomId, startDate, endDate);
                    var message = _responseGenerator.GeneratePricingResponse(trends, intent);

                    return new ChatbotResponse { Message = message };
                }
                catch (Exception)
                {
                    return new ChatbotResponse
                    {
                        Message = $"I can analyze pricing trends for {intent.RoomType ?? "rooms"} but need more historical data. Current base prices start at £{room.BasePrice:F2} per night."
                    };
                }
            }

            return new ChatbotResponse
            {
                Message = "I couldn't find pricing information for the specified room type. Please check our available room types."
            };
        }

        private async Task<ChatbotResponse> ProcessRecommendationQuery(UserIntent intent)
        {
            var targetDate = intent.TargetDate ?? DateTime.Today.AddDays(7);
            var endDate = intent.DateRange?.EndDate ?? targetDate.AddDays(7);

            var rooms = await _roomService.GetAllRoomsAsync();
            var predictions = new List<AvailabilityPrediction>();
            var allPricingTrends = new List<PricingTrend>();

            foreach (var room in rooms.Take(3)) // Limit to top 3 room types for performance
            {
                try
                {
                    var prediction = await _predictionService.PredictAvailabilityAsync(room.RoomId, targetDate);
                    predictions.Add(prediction);

                    var pricingTrends = await _predictionService.PredictPricingTrendsAsync(room.RoomId, targetDate, endDate);
                    allPricingTrends.AddRange(pricingTrends);
                }
                catch (Exception)
                {
                    // If prediction fails, create a basic recommendation
                    predictions.Add(new AvailabilityPrediction
                    {
                        RoomId = room.RoomId,
                        RoomType = room.RoomType,
                        PredictionDate = targetDate,
                        AvailabilityProbability = 0.5, // Default assumption
                        Confidence = 0.3
                    });
                }
            }

            var message = _responseGenerator.GenerateRecommendationResponse(intent, predictions, allPricingTrends);
            return new ChatbotResponse { Message = message };
        }

        private async Task<ChatbotResponse> ProcessTrendAnalysisQuery(UserIntent intent)
        {
            try
            {
                var seasonalTrends = await _patternAnalysis.AnalyzeSeasonalTrendsAsync(intent.RoomType);
                var message = _responseGenerator.GenerateTrendAnalysisResponse(seasonalTrends, intent);

                return new ChatbotResponse { Message = message };
            }
            catch (Exception)
            {
                return new ChatbotResponse
                {
                    Message = "I don't have enough historical data to analyze trends yet. As we collect more booking data, I'll be able to provide detailed seasonal and pattern analysis."
                };
            }
        }

        private async Task<ChatbotResponse> ProcessRoomComparisonQuery(UserIntent intent)
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            var comparisons = new List<string>();
            var targetDate = intent.TargetDate ?? DateTime.Today.AddDays(7);

            foreach (var room in rooms.Take(3))
            {
                try
                {
                    var prediction = await _predictionService.PredictAvailabilityAsync(room.RoomId, targetDate);
                    var pricingTrends = await _predictionService.PredictPricingTrendsAsync(room.RoomId, targetDate, targetDate.AddDays(1));

                    var avgPrice = pricingTrends.Any() ? pricingTrends.Average(t => t.PredictedPrice) : room.BasePrice;
                    comparisons.Add($"{room.RoomType}: {prediction.AvailabilityProbability * 100:F0}% availability, £{avgPrice:F2} avg price");
                }
                catch (Exception)
                {
                    // Fallback to basic info
                    comparisons.Add($"{room.RoomType}: Base price £{room.BasePrice:F2}/night, Capacity: {room.Capacity}");
                }
            }

            var message = $"Here's a comparison of room types for {intent.TargetDate?.ToString("MMM dd") ?? "your dates"}:\n\n• " +
                         string.Join("\n• ", comparisons);

            return new ChatbotResponse { Message = message };
        }

        private async Task<ChatbotResponse> ProcessBookingHelpQuery(UserIntent intent)
        {
            var helpResponses = new[]
            {
                "I can help you with several booking-related tasks:\n\n• Check room availability predictions\n• Analyze pricing trends\n• Recommend optimal booking dates\n• Compare different room types\n• Provide seasonal booking insights\n\nWhat would you like to know?",
                "Here's how I can assist you:\n\n• Ask me about availability: 'What's the availability for next weekend?'\n• Get pricing info: 'Show me pricing trends for deluxe rooms'\n• Get recommendations: 'When's the best time to book?'\n• Compare options: 'Compare all room types'\n\nTry asking me a specific question!",
                "I'm your booking assistant! I can analyze patterns and predict:\n\n• Room availability by date\n• Price trends and optimal booking times\n• Seasonal demand patterns\n• Best value recommendations\n\nWhat booking decision can I help you with?"
            };

            var random = new Random();
            var message = helpResponses[random.Next(helpResponses.Length)];

            return new ChatbotResponse { Message = message };
        }

        private async Task<ChatbotResponse> ProcessGeneralQuery(UserIntent intent)
        {
            var responses = new[]
            {
                "Hello! I'm your hotel booking assistant. I can help you find the best rooms and dates for your stay. Try asking me about availability, pricing trends, or booking recommendations!",
                "Hi there! I specialize in analyzing booking patterns to help you make informed decisions. Ask me about room availability, price predictions, or when's the best time to book!",
                "Welcome! I'm here to help with your hotel booking needs. I can predict availability, analyze pricing trends, and recommend optimal booking times. What would you like to know?"
            };

            var random = new Random();
            var message = responses[random.Next(responses.Length)];

            return new ChatbotResponse { Message = message };
        }

        private List<QuickReply> GenerateQuickReplies(UserIntent intent)
        {
            var replies = new List<QuickReply>();

            if (intent.Type == QueryType.General)
            {
                replies.AddRange(new[]
                {
                    new QuickReply { Text = "Check availability", Value = "availability next week", Action = "query" },
                    new QuickReply { Text = "Price trends", Value = "pricing trends", Action = "query" },
                    new QuickReply { Text = "Get recommendations", Value = "recommend best dates", Action = "query" },
                    new QuickReply { Text = "Compare rooms", Value = "compare room types", Action = "query" }
                });
            }
            else
            {
                replies.AddRange(new[]
                {
                    new QuickReply { Text = "More details", Value = "tell me more", Action = "query" },
                    new QuickReply { Text = "Different dates", Value = "check other dates", Action = "query" },
                    new QuickReply { Text = "Book now", Value = "", Action = "book" },
                    new QuickReply { Text = "Compare rooms", Value = "compare all room types", Action = "query" }
                });
            }

            return replies;
        }

        private async Task<List<ActionableInsight>> GenerateActionableInsights(UserIntent intent)
        {
            var insights = new List<ActionableInsight>();

            if (intent.Type == QueryType.AvailabilityPrediction || intent.Type == QueryType.BookingRecommendation)
            {
                insights.Add(new ActionableInsight
                {
                    Title = "Create Booking",
                    Description = "Ready to book? Create a new reservation with your preferred dates.",
                    ActionUrl = "/Booking/Create",
                    ActionText = "Book Now"
                });
            }

            if (intent.Type == QueryType.PricingTrends)
            {
                insights.Add(new ActionableInsight
                {
                    Title = "View All Rooms",
                    Description = "Compare all available room types and their current pricing.",
                    ActionUrl = "/Room/Index",
                    ActionText = "View Rooms"
                });
            }

            insights.Add(new ActionableInsight
            {
                Title = "Check Room Availability",
                Description = "Search for available rooms on specific dates.",
                ActionUrl = "/Room/Availability",
                ActionText = "Search Availability"
            });

            if (intent.Type == QueryType.TrendAnalysis)
            {
                insights.Add(new ActionableInsight
                {
                    Title = "Weekly Reports",
                    Description = "View detailed booking reports and analytics.",
                    ActionUrl = "/Booking/WeeklyReport",
                    ActionText = "View Reports"
                });
            }

            return insights;
        }
    }
} 