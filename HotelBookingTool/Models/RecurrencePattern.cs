using System.ComponentModel.DataAnnotations;

namespace HotelBookingTool.Models
{
    public class RecurrencePattern
    {
        public int PatternId { get; set; }

        [Required]
        public RecurrenceFrequency Frequency { get; set; }

        public List<int> DaysOfWeek { get; set; } = new List<int>();

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Range(1, 365)]
        public int Interval { get; set; } = 1;

        [Range(1, 100)]
        public int? MaxOccurrences { get; set; }

        // Navigation property
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
} 