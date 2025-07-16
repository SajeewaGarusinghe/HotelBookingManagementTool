using HotelBookingTool.Models;

namespace HotelBookingTool.Data
{
    public class GuestRepository : IGuestRepository
    {
        private static List<Guest> _guests = new List<Guest>();
        private static int _nextId = 1;

        public async Task<List<Guest>> GetAllGuestsAsync()
        {
            await Task.Delay(1);
            return _guests.OrderBy(g => g.Name).ToList();
        }

        public async Task<Guest?> GetGuestByIdAsync(int id)
        {
            await Task.Delay(1);
            return _guests.FirstOrDefault(g => g.GuestId == id);
        }

        public async Task<Guest?> GetGuestByEmailAsync(string email)
        {
            await Task.Delay(1);
            return _guests.FirstOrDefault(g => g.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<Guest> CreateGuestAsync(Guest guest)
        {
            await Task.Delay(1);
            guest.GuestId = _nextId++;
            guest.CreatedDate = DateTime.Now;
            _guests.Add(guest);
            return guest;
        }

        public async Task<Guest> UpdateGuestAsync(Guest guest)
        {
            await Task.Delay(1);
            var existingGuest = _guests.FirstOrDefault(g => g.GuestId == guest.GuestId);
            if (existingGuest != null)
            {
                var index = _guests.IndexOf(existingGuest);
                _guests[index] = guest;
            }
            return guest;
        }

        public async Task<bool> DeleteGuestAsync(int id)
        {
            await Task.Delay(1);
            var guest = _guests.FirstOrDefault(g => g.GuestId == id);
            if (guest != null)
            {
                _guests.Remove(guest);
                return true;
            }
            return false;
        }

        public async Task<List<Guest>> SearchGuestsByNameAsync(string name)
        {
            await Task.Delay(1);
            return _guests.Where(g => g.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                         .OrderBy(g => g.Name)
                         .ToList();
        }

        // Helper method to clear data (useful for testing)
        public static void ClearData()
        {
            _guests.Clear();
            _nextId = 1;
        }
    }
} 