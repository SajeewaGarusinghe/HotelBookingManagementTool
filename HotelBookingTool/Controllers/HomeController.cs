using System.Diagnostics;
using HotelBookingTool.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingTool.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Redirect to the main booking dashboard
            return RedirectToAction("Index", "Booking");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
