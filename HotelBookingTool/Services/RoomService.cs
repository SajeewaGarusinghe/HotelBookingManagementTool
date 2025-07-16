using HotelBookingTool.Data;
using HotelBookingTool.Models;

namespace HotelBookingTool.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IBookingRepository _bookingRepository;

        public RoomService(IRoomRepository roomRepository, IBookingRepository bookingRepository)
        {
            _roomRepository = roomRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<List<Room>> GetAllRoomsAsync()
        {
            return await _roomRepository.GetAllRoomsAsync();
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            return await _roomRepository.GetRoomByIdAsync(id);
        }

        public async Task<Room> CreateRoomAsync(Room room)
        {
            // Validate room data
            if (string.IsNullOrWhiteSpace(room.RoomType))
                throw new ArgumentException("Room type is required");

            if (room.Capacity <= 0)
                throw new ArgumentException("Capacity must be greater than 0");

            if (room.BasePrice <= 0)
                throw new ArgumentException("Base price must be greater than 0");

            // Set default values
            if (room.Amenities == null)
                room.Amenities = new List<string>();

            room.IsActive = true;

            return await _roomRepository.CreateRoomAsync(room);
        }

        public async Task<Room> UpdateRoomAsync(Room room)
        {
            var existingRoom = await _roomRepository.GetRoomByIdAsync(room.RoomId);
            if (existingRoom == null)
                throw new ArgumentException("Room not found");

            // Validate room data
            if (string.IsNullOrWhiteSpace(room.RoomType))
                throw new ArgumentException("Room type is required");

            if (room.Capacity <= 0)
                throw new ArgumentException("Capacity must be greater than 0");

            if (room.BasePrice <= 0)
                throw new ArgumentException("Base price must be greater than 0");

            return await _roomRepository.UpdateRoomAsync(room);
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            // Check if room has active bookings
            var activeBookings = await _bookingRepository.GetBookingsByRoomIdAsync(id);
            var hasActiveBookings = activeBookings.Any(b => b.IsActive && b.CheckOutDate > DateTime.Now);

            if (hasActiveBookings)
            {
                throw new InvalidOperationException("Cannot delete room with active bookings");
            }

            return await _roomRepository.DeleteRoomAsync(id);
        }

        public async Task<List<Room>> GetRoomsByTypeAsync(string roomType)
        {
            return await _roomRepository.GetRoomsByTypeAsync(roomType);
        }

        public async Task<List<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut)
        {
            return await _roomRepository.GetAvailableRoomsAsync(checkIn, checkOut);
        }

        public async Task<List<string>> GetRoomTypesAsync()
        {
            var rooms = await _roomRepository.GetActiveRoomsAsync();
            return rooms.Select(r => r.RoomType).Distinct().OrderBy(t => t).ToList();
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId = null)
        {
            return await _bookingRepository.IsRoomAvailableAsync(roomId, checkIn, checkOut, excludeBookingId);
        }
    }
} 