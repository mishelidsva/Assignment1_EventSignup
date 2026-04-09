using System.Diagnostics;  
using Assignment1_EventSignup.Models;  
using Microsoft.AspNetCore.Mvc;  

namespace Assignment1_EventSignup.Controllers
{
    public class HomeController : Controller  // HomeController handles default pages like Index, Privacy, and Error
    {
        private readonly ILogger<HomeController> _logger;  // Logger object for logging messages/errors

        public HomeController(ILogger<HomeController> logger)  // Constructor with dependency injection for logger
        {
            _logger = logger;  // Assign injected logger to private field
        }

        public IActionResult Index()  // Action method for home page
        {
            return View();  // Returns Index view
        }

        public IActionResult Privacy()  // Action method for privacy page
        {
            return View();  // Returns Privacy view
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]  // Disables caching for error page
        public IActionResult Error()  // Action method for error page
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });  // Passes RequestId to Error view
        }
    }
}