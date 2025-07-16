using HotelBookingTool.Models;

namespace HotelBookingTool.Services
{
    public interface IChatbotService
    {
        Task<ChatbotResponse> ProcessQueryAsync(string userQuery);
    }

    public interface INaturalLanguageProcessor
    {
        UserIntent ParseQuery(string query);
    }

    public interface IChatbotResponseGenerator
    {
        string GenerateAvailabilityResponse(AvailabilityPrediction prediction, UserIntent intent);
        string GeneratePricingResponse(List<PricingTrend> trends, UserIntent intent);
        string GenerateRecommendationResponse(UserIntent intent, List<AvailabilityPrediction> predictions, List<PricingTrend> pricingTrends);
        string GenerateTrendAnalysisResponse(SeasonalTrends trends, UserIntent intent);
    }

    public interface IPatternAnalysisService
    {
        Task<List<BookingPattern>> AnalyzeHistoricalPatternsAsync(DateTime startDate, DateTime endDate, int? roomId = null);
        Task<SeasonalTrends> AnalyzeSeasonalTrendsAsync(string? roomType = null);
    }

    public interface IAdvancedPredictionService
    {
        Task<AvailabilityPrediction> PredictAvailabilityAsync(int roomId, DateTime targetDate, int analysisWindowDays = 90);
        Task<List<PricingTrend>> PredictPricingTrendsAsync(int roomId, DateTime startDate, DateTime endDate);
    }
} 