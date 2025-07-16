using Microsoft.AspNetCore.Mvc;

namespace HotelBookingTool.Controllers
{
    public class AssistantController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
} 