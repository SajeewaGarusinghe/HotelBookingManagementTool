using System.ComponentModel.DataAnnotations;

namespace HotelBookingTool.Models.ViewModels
{
    public class RoomIndexViewModel
    {
        public List<Room> Rooms { get; set; } = new List<Room>();
        public string? RoomTypeFilter { get; set; }
        public bool ShowActiveOnly { get; set; } = true;
        public List<string> RoomTypes { get; set; } = new List<string>();
    }

    public class CreateRoomViewModel
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "Room Type")]
        public string RoomType { get; set; } = string.Empty;

        [Required]
        [Range(1, 10)]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; } = 2;

        [Required]
        [Range(0.01, 10000)]
        [Display(Name = "Base Price ($)")]
        [DataType(DataType.Currency)]
        public decimal BasePrice { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Amenities (one per line)")]
        public string AmenitiesText { get; set; } = string.Empty;

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        // Helper property to work with amenities
        public List<string> Amenities
        {
            get
            {
                return AmenitiesText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(a => a.Trim())
                                  .Where(a => !string.IsNullOrWhiteSpace(a))
                                  .ToList();
            }
            set
            {
                AmenitiesText = string.Join("\n", value);
            }
        }
    }

    public class EditRoomViewModel : CreateRoomViewModel
    {
        public int RoomId { get; set; }
        public bool HasActiveBookings { get; set; }
        public int TotalBookings { get; set; }
    }

    public class RoomDetailsViewModel
    {
        public Room Room { get; set; } = new Room();
        public List<Booking> RecentBookings { get; set; } = new List<Booking>();
        public List<Booking> UpcomingBookings { get; set; } = new List<Booking>();
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalBookings { get; set; }
        public double AverageOccupancyRate { get; set; }
    }

    public class RoomAvailabilityViewModel
    {
        [Required]
        [Display(Name = "Check-in Date")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; } = DateTime.Today.AddDays(1);

        [Required]
        [Display(Name = "Check-out Date")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(2);

        [Display(Name = "Room Type Filter")]
        public string? RoomTypeFilter { get; set; }

        [Display(Name = "Minimum Capacity")]
        public int? MinCapacity { get; set; }

        [Display(Name = "Maximum Price")]
        public decimal? MaxPrice { get; set; }

        public List<Room> AvailableRooms { get; set; } = new List<Room>();
        public List<string> RoomTypes { get; set; } = new List<string>();
        public bool SearchPerformed { get; set; } = false;
    }
} 