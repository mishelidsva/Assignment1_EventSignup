using Microsoft.AspNetCore.Mvc;
using Assignment1_EventSignup.Models;

namespace Assignment1_EventSignup.Controllers
{
    public class EventsController : Controller
    {
        private static readonly List<Event> _events = new()
        {
            new Event { Id = 1, Title = "Career Fair", Date = new DateTime(2026, 2, 1), Location = "Gym" },
            new Event { Id = 2, Title = "Tech Talk", Date = new DateTime(2026, 2, 8), Location = "Auditorium" },
            new Event { Id = 3, Title = "Hack Night", Date = new DateTime(2026, 2, 15), Location = "Library" }
        };

        // Event Manager page
        public IActionResult Index()
        {
            return View(_events); // View(model)
        }

        // Manage Attendees page (GET)
        public IActionResult Manage(int id)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id); // LINQ/lambda
            if (ev == null) return NotFound();

            ViewData["EventTitle"] = ev.Title; // ViewData requirement
            return View(ev); // View(model)
        }

        // Manage Attendees page (POST) - signup
        [HttpPost]
        public IActionResult Manage(int id, string name, string email)
        {
            var ev = _events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(email))
            {
                ev.Attendees.Add(new Attendee { Name = name.Trim(), Email = email.Trim() });
                TempData["Message"] = "Attendee registered!";
            }

            return RedirectToAction(nameof(Manage), new { id });
        }
    }
}
