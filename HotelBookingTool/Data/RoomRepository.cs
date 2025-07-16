using HotelBookingTool.Models;

namespace HotelBookingTool.Data
{
    public class RoomRepository : IRoomRepository
    {
        private static List<Room> _rooms = new List<Room>();
        private static int _nextId = 1;
        private readonly IBookingRepository _bookingRepository;

        public RoomRepository(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<List<Room>> GetAllRoomsAsync()
        {
            await Task.Delay(1);
            return _rooms.OrderBy(r => r.RoomType).ToList();
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            await Task.Delay(1);
            return _rooms.FirstOrDefault(r => r.RoomId == id);
        }

        public async Task<Room> CreateRoomAsync(Room room)
        {
            await Task.Delay(1);
            room.RoomId = _nextId++;
            _rooms.Add(room);
            return room;
        }

        public async Task<Room> UpdateRoomAsync(Room room)
        {
            await Task.Delay(1);
            var existingRoom = _rooms.FirstOrDefault(r => r.RoomId == room.RoomId);
            if (existingRoom != null)
            {
                var index = _rooms.IndexOf(existingRoom);
                _rooms[index] = room;
            }
            return room;
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            await Task.Delay(1);
            var room = _rooms.FirstOrDefault(r => r.RoomId == id);
            if (room != null)
            {
                // Check if room has active bookings
                var activeBookings = await _bookingRepository.GetBookingsByRoomIdAsync(id);
                var hasActiveBookings = activeBookings.Any(b => b.IsActive && b.CheckOutDate > DateTime.Now);
                
                if (hasActiveBookings)
                {
                    return false; // Cannot delete room with active bookings
                }
                
                _rooms.Remove(room);
                return true;
            }
            return false;
        }

        public async Task<List<Room>> GetRoomsByTypeAsync(string roomType)
        {
            await Task.Delay(1);
            return _rooms.Where(r => r.RoomType.Equals(roomType, StringComparison.OrdinalIgnoreCase) && r.IsActive)
                         .ToList();
        }

        public async Task<List<Room>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut)
        {
            await Task.Delay(1);
            var availableRooms = new List<Room>();
            
            foreach (var room in _rooms.Where(r => r.IsActive))
            {
                if (await _bookingRepository.IsRoomAvailableAsync(room.RoomId, checkIn, checkOut))
                {
                    availableRooms.Add(room);
                }
            }
            
            return availableRooms.OrderBy(r => r.RoomType).ToList();
        }

        public async Task<List<Room>> GetActiveRoomsAsync()
        {
            await Task.Delay(1);
            return _rooms.Where(r => r.IsActive).OrderBy(r => r.RoomType).ToList();
        }

        // Helper method to clear data (useful for testing)
        public static void ClearData()
        {
            _rooms.Clear();
            _nextId = 1;
        }
    }
} 