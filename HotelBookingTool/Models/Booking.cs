using System.ComponentModel.DataAnnotations;

namespace HotelBookingTool.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int GuestId { get; set; }

        [Required]
        [StringLength(100)]
        public string GuestName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string ContactEmail { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string ContactPhone { get; set; } = string.Empty;

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        public int RoomId { get; set; }

        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsRecurring { get; set; } = false;

        public int? RecurrencePatternId { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        // Navigation properties
        public virtual Guest? Guest { get; set; }
        public virtual Room? Room { get; set; }
        public virtual RecurrencePattern? RecurrencePattern { get; set; }
        public virtual ICollection<SpecialRequest> SpecialRequests { get; set; } = new List<SpecialRequest>();

        // Calculated properties
        public int NightCount => (CheckOutDate - CheckInDate).Days;
        public bool IsActive => Status != BookingStatus.Cancelled && Status != BookingStatus.NoShow;
    }
} 