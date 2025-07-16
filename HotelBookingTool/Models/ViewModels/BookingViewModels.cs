using System.ComponentModel.DataAnnotations;
using HotelBookingTool.Models.DTOs;

namespace HotelBookingTool.Models.ViewModels
{
    public class BookingIndexViewModel
    {
        public List<Booking> Bookings { get; set; } = new List<Booking>();
        public string? StatusFilter { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? SearchTerm { get; set; }
    }

    public class CreateBookingViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Guest Name")]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string ContactEmail { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        [Display(Name = "Phone")]
        public string ContactPhone { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Check-in Date")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);

        [Required]
        [Display(Name = "Check-out Date")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(2);

        [Required]
        [Display(Name = "Room")]
        public int RoomId { get; set; }

        [Display(Name = "Is Recurring")]
        public bool IsRecurring { get; set; } = false;

        [StringLength(1000)]
        [Display(Name = "Notes")]
        public string Notes { get; set; } = string.Empty;

        // Navigation properties for dropdowns
        public List<Room> AvailableRooms { get; set; } = new List<Room>();
        public decimal EstimatedTotal { get; set; }

        // Special requests
        public List<CreateSpecialRequestViewModel> SpecialRequests { get; set; } = new List<CreateSpecialRequestViewModel>();

        // Recurrence pattern (if recurring)
        public RecurrencePatternViewModel? RecurrencePattern { get; set; }
    }

    public class EditBookingViewModel : CreateBookingViewModel
    {
        public int BookingId { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class BookingDetailsViewModel
    {
        public Booking Booking { get; set; } = new Booking();
        public List<SpecialRequest> SpecialRequests { get; set; } = new List<SpecialRequest>();
        public bool CanEdit { get; set; }
        public bool CanCancel { get; set; }
    }

    public class CreateSpecialRequestViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Request Type")]
        public string RequestType { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Priority")]
        public RequestPriority Priority { get; set; } = RequestPriority.Medium;

        [StringLength(500)]
        [Display(Name = "Notes")]
        public string Notes { get; set; } = string.Empty;
    }

    public class RecurrencePatternViewModel
    {
        [Required]
        [Display(Name = "Frequency")]
        public RecurrenceFrequency Frequency { get; set; }

        [Range(1, 365)]
        [Display(Name = "Interval")]
        public int Interval { get; set; } = 1;

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        [Range(1, 100)]
        [Display(Name = "Max Occurrences")]
        public int? MaxOccurrences { get; set; }

        [Display(Name = "Days of Week")]
        public List<int> DaysOfWeek { get; set; } = new List<int>();
    }

    public class WeeklyReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<DayData> Days { get; set; } = new List<DayData>();
        public int TotalBookings { get; set; }
        public int TotalRequests { get; set; }
        public decimal TotalRevenue { get; set; }
        public Dictionary<string, int> BookingsByRoomType { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> RequestsByType { get; set; } = new Dictionary<string, int>();
    }
} 