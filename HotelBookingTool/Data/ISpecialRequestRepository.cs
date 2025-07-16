using HotelBookingTool.Models;

namespace HotelBookingTool.Data
{
    public interface ISpecialRequestRepository
    {
        Task<List<SpecialRequest>> GetAllRequestsAsync();
        Task<SpecialRequest?> GetRequestByIdAsync(int id);
        Task<SpecialRequest> CreateRequestAsync(SpecialRequest request);
        Task<SpecialRequest> UpdateRequestAsync(SpecialRequest request);
        Task<bool> DeleteRequestAsync(int id);
        Task<List<SpecialRequest>> GetRequestsByBookingIdAsync(int bookingId);
        Task<List<SpecialRequest>> GetRequestsByStatusAsync(RequestStatus status);
        Task<List<SpecialRequest>> GetRequestsByPriorityAsync(RequestPriority priority);
        Task<List<SpecialRequest>> GetRequestsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
} 