using System.ComponentModel.DataAnnotations;

namespace HotelBookingTool.Models
{
    public class Guest
    {
        public int GuestId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(50)]
        public string PreferredRoomType { get; set; } = string.Empty;

        [StringLength(20)]
        public string LoyaltyStatus { get; set; } = "Standard";

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
} 