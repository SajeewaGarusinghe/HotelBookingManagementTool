using System.ComponentModel.DataAnnotations;

namespace HotelBookingTool.Models
{
    public class SpecialRequest
    {
        public int RequestId { get; set; }

        public int BookingId { get; set; }

        [Required]
        [StringLength(100)]
        public string RequestType { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        public RequestPriority Priority { get; set; } = RequestPriority.Medium;

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public DateTime? CompletedDate { get; set; }

        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;

        // Navigation property
        public virtual Booking? Booking { get; set; }
    }
} 