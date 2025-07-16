using System.ComponentModel.DataAnnotations;

namespace HotelBookingTool.Models
{
    public class Room
    {
        public int RoomId { get; set; }

        [Required]
        [StringLength(50)]
        public string RoomType { get; set; } = string.Empty;

        [Required]
        [Range(1, 10)]
        public int Capacity { get; set; }

        [Required]
        [Range(0.01, 10000)]
        public decimal BasePrice { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public List<string> Amenities { get; set; } = new List<string>();

        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
} 