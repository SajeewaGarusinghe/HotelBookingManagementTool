using HotelBookingTool.Models;

namespace HotelBookingTool.Data
{
    public interface IGuestRepository
    {
        Task<List<Guest>> GetAllGuestsAsync();
        Task<Guest?> GetGuestByIdAsync(int id);
        Task<Guest?> GetGuestByEmailAsync(string email);
        Task<Guest> CreateGuestAsync(Guest guest);
        Task<Guest> UpdateGuestAsync(Guest guest);
        Task<bool> DeleteGuestAsync(int id);
        Task<List<Guest>> SearchGuestsByNameAsync(string name);
    }
} 