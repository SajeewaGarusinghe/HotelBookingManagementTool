using Microsoft.AspNetCore.Mvc;
using HotelBookingTool.Models;
using HotelBookingTool.Services;

namespace HotelBookingTool.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatbotController : ControllerBase
    {
        private readonly IChatbotService _chatbotService;

        public ChatbotController(IChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        [HttpPost("query")]
        public async Task<IActionResult> ProcessQuery([FromBody] ChatQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.Message))
            {
                return BadRequest(new { error = "Message cannot be empty" });
            }

            try
            {
                var response = await _chatbotService.ProcessQueryAsync(query.Message);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred processing your request" });
            }
        }

        [HttpGet("suggestions")]
        public IActionResult GetSuggestions()
        {
            var suggestions = new[]
            {
                "What's the availability for next weekend?",
                "Show me pricing trends for deluxe rooms",
                "Recommend the best dates to book",
                "Compare room types for next month",
                "What are the seasonal trends?",
                "When is the best time to book a suite?",
                "What's the cheapest time to visit?",
                "How does weekend pricing compare to weekdays?",
                "What amenities are included with each room type?",
                "Help me choose the right room"
            };

            return Ok(suggestions);
        }

        [HttpGet("room-types")]
        public async Task<IActionResult> GetRoomTypes()
        {
            try
            {
                // This would typically come from the room service
                var roomTypes = new[] { "Standard", "Deluxe", "Suite" };
                return Ok(roomTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Unable to fetch room types" });
            }
        }

        [HttpPost("feedback")]
        public IActionResult SubmitFeedback([FromBody] ChatbotFeedback feedback)
        {
            // Log feedback for improving the chatbot
            // In a real implementation, you'd save this to a database
            return Ok(new { message = "Thank you for your feedback!" });
        }
    }

    public class ChatbotFeedback
    {
        public string? SessionId { get; set; }
        public string Query { get; set; } = string.Empty;
        public string Response { get; set; } = string.Empty;
        public bool IsHelpful { get; set; }
        public string? Comments { get; set; }
    }
} 