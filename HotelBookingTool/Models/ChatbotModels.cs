using System.ComponentModel.DataAnnotations;

namespace HotelBookingTool.Models
{
    public class UserIntent
    {
        public QueryType Type { get; set; }
        public string? RoomType { get; set; }
        public DateTime? TargetDate { get; set; }
        public DateRange? DateRange { get; set; }
        public List<string> SpecificRequirements { get; set; } = new List<string>();
        public double Confidence { get; set; }
        public string OriginalQuery { get; set; } = string.Empty;
    }

    public class DateRange
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class SeasonalTrends
    {
        public Dictionary<int, double> MonthlyOccupancy { get; set; } = new Dictionary<int, double>();
        public Dictionary<DayOfWeek, double> DayOfWeekOccupancy { get; set; } = new Dictionary<DayOfWeek, double>();
        public double WeekendOccupancy { get; set; }
        public double WeekdayOccupancy { get; set; }
        public int PeakMonth { get; set; }
        public int LowMonth { get; set; }
    }

    public class ChatbotResponse
    {
        public string Message { get; set; } = string.Empty;
        public List<QuickReply> QuickReplies { get; set; } = new List<QuickReply>();
        public List<ActionableInsight> Insights { get; set; } = new List<ActionableInsight>();
        public double ConfidenceScore { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class QuickReply
    {
        public string Text { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }

    public class ActionableInsight
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ActionUrl { get; set; } = string.Empty;
        public string ActionText { get; set; } = string.Empty;
    }

    public class BookingPattern
    {
        public DateTime Date { get; set; }
        public int RoomId { get; set; }
        public string RoomType { get; set; } = string.Empty;
        public bool IsBooked { get; set; }
        public decimal Price { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public int Month { get; set; }
        public int DayOfMonth { get; set; }
        public bool IsWeekend { get; set; }
        public bool IsHoliday { get; set; }
    }

    public class AvailabilityPrediction
    {
        public int RoomId { get; set; }
        public string RoomType { get; set; } = string.Empty;
        public DateTime PredictionDate { get; set; }
        public double AvailabilityProbability { get; set; }
        public double Confidence { get; set; }
        public string RecommendedAction { get; set; } = string.Empty;
        public List<string> InfluencingFactors { get; set; } = new List<string>();
        public PredictionMetrics? Metrics { get; set; }
    }

    public class PricingTrend
    {
        public DateTime Date { get; set; }
        public decimal PredictedPrice { get; set; }
        public decimal BasePrice { get; set; }
        public double DemandMultiplier { get; set; }
        public string TrendDirection { get; set; } = string.Empty;
        public List<string> PriceFactors { get; set; } = new List<string>();
    }

    public class PredictionMetrics
    {
        public double AccuracyScore { get; set; }
        public int DataPointsUsed { get; set; }
        public DateTime LastUpdated { get; set; }
        public string ModelVersion { get; set; } = "1.0";
    }

    public class ChatQuery
    {
        [Required]
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
    }

    public enum QueryType
    {
        General,
        AvailabilityPrediction,
        PricingTrends,
        BookingRecommendation,
        TrendAnalysis,
        RoomComparison,
        BookingHelp
    }
} 