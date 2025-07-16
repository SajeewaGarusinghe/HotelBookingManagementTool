using HotelBookingTool.Models;

namespace HotelBookingTool.Data
{
    public class SpecialRequestRepository : ISpecialRequestRepository
    {
        private static List<SpecialRequest> _requests = new List<SpecialRequest>();
        private static int _nextId = 1;

        public async Task<List<SpecialRequest>> GetAllRequestsAsync()
        {
            await Task.Delay(1);
            return _requests.OrderBy(r => r.RequestDate).ToList();
        }

        public async Task<SpecialRequest?> GetRequestByIdAsync(int id)
        {
            await Task.Delay(1);
            return _requests.FirstOrDefault(r => r.RequestId == id);
        }

        public async Task<SpecialRequest> CreateRequestAsync(SpecialRequest request)
        {
            await Task.Delay(1);
            request.RequestId = _nextId++;
            request.RequestDate = DateTime.Now;
            _requests.Add(request);
            return request;
        }

        public async Task<SpecialRequest> UpdateRequestAsync(SpecialRequest request)
        {
            await Task.Delay(1);
            var existingRequest = _requests.FirstOrDefault(r => r.RequestId == request.RequestId);
            if (existingRequest != null)
            {
                var index = _requests.IndexOf(existingRequest);
                _requests[index] = request;
            }
            return request;
        }

        public async Task<bool> DeleteRequestAsync(int id)
        {
            await Task.Delay(1);
            var request = _requests.FirstOrDefault(r => r.RequestId == id);
            if (request != null)
            {
                _requests.Remove(request);
                return true;
            }
            return false;
        }

        public async Task<List<SpecialRequest>> GetRequestsByBookingIdAsync(int bookingId)
        {
            await Task.Delay(1);
            return _requests.Where(r => r.BookingId == bookingId).OrderBy(r => r.RequestDate).ToList();
        }

        public async Task<List<SpecialRequest>> GetRequestsByStatusAsync(RequestStatus status)
        {
            await Task.Delay(1);
            return _requests.Where(r => r.Status == status).OrderBy(r => r.RequestDate).ToList();
        }

        public async Task<List<SpecialRequest>> GetRequestsByPriorityAsync(RequestPriority priority)
        {
            await Task.Delay(1);
            return _requests.Where(r => r.Priority == priority).OrderBy(r => r.RequestDate).ToList();
        }

        public async Task<List<SpecialRequest>> GetRequestsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            await Task.Delay(1);
            return _requests.Where(r => r.RequestDate >= startDate && r.RequestDate <= endDate)
                           .OrderBy(r => r.RequestDate)
                           .ToList();
        }

        // Helper method to clear data (useful for testing)
        public static void ClearData()
        {
            _requests.Clear();
            _nextId = 1;
        }
    }
} 