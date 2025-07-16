namespace HotelBookingTool.Models.DTOs
{
    public class BookingResult
    {
        public bool Success { get; set; }
        public Booking? Booking { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public string Message { get; set; } = string.Empty;
    }

    public class CreateBookingRequest
    {
        public string GuestName { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int RoomId { get; set; }
        public bool IsRecurring { get; set; } = false;
        public RecurrencePattern? RecurrencePattern { get; set; }
        public List<SpecialRequest> SpecialRequests { get; set; } = new List<SpecialRequest>();
        public string Notes { get; set; } = string.Empty;
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class WeeklyReportData
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<DayData> Days { get; set; } = new List<DayData>();
        public int TotalBookings { get; set; }
        public int TotalRequests { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class DayData
    {
        public DateTime Date { get; set; }
        public List<Booking> Bookings { get; set; } = new List<Booking>();
        public List<SpecialRequest> SpecialRequests { get; set; } = new List<SpecialRequest>();
        public string DayName => Date.ToString("dddd");
    }
} 