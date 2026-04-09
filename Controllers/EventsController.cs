using Assignment1_EventSignup.Data;
using Assignment1_EventSignup.Models;
using Assignment1_EventSignup.Services;
using Assignment1_EventSignup.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Assignment1_EventSignup.Controllers
{
    [Authorize]
    [Route("events")]
    public class EventsController : Controller
    {
        private readonly EventManagerContext _context;
        private readonly BlobService _blobService;

        public EventsController(EventManagerContext context, BlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        [AllowAnonymous]
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events.ToListAsync();
            return View(events);
        }

        [AllowAnonymous]
        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            return View(ev);
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View(new EventCreateEditViewModel
            {
                Date = DateTime.Now
            });
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string? bannerUrl = await _blobService.UploadFileAsync(model.BannerImage);

            var ev = new Event
            {
                Title = model.Title,
                Description = model.Description,
                Date = model.Date,
                Location = model.Location,
                BannerUrl = bannerUrl ?? ""
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            var vm = new EventCreateEditViewModel
            {
                Id = ev.Id,
                Title = ev.Title,
                Description = ev.Description,
                Date = ev.Date,
                Location = ev.Location,
                BannerUrl = ev.BannerUrl
            };

            return View(vm);
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EventCreateEditViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            ev.Title = model.Title;
            ev.Description = model.Description;
            ev.Date = model.Date;
            ev.Location = model.Location;

            if (model.BannerImage != null)
            {
                var bannerUrl = await _blobService.UploadFileAsync(model.BannerImage);
                if (!string.IsNullOrEmpty(bannerUrl))
                {
                    ev.BannerUrl = bannerUrl;
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();

            return View(ev);
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            _context.Attendees.RemoveRange(ev.Attendees);
            _context.Events.Remove(ev);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("{eventId:int}/attendees")]
        public async Task<IActionResult> Attendees(int eventId)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (ev == null) return NotFound();

            return View(ev);
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("{eventId:int}/attendees/create")]
        public async Task<IActionResult> CreateAttendee(int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId);
            if (ev == null) return NotFound();

            ViewBag.EventId = ev.Id;
            ViewBag.EventTitle = ev.Title;
            return View(new Attendee());
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{eventId:int}/attendees/create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAttendee(int eventId, Attendee attendee)
        {
            var ev = await _context.Events.FindAsync(eventId);
            if (ev == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.EventId = ev.Id;
                ViewBag.EventTitle = ev.Title;
                return View(attendee);
            }

            attendee.Id = Guid.NewGuid().ToString();
            attendee.EventId = eventId;

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Attendees), new { eventId });
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("{eventId:int}/attendees/edit/{id}")]
        public async Task<IActionResult> EditAttendee(int eventId, string id)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);

            if (attendee == null) return NotFound();

            ViewBag.EventId = eventId;
            return View(attendee);
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{eventId:int}/attendees/edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAttendee(int eventId, string id, Attendee model)
        {
            if (id != model.Id)
                return NotFound();

            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);

            if (attendee == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.EventId = eventId;
                return View(model);
            }

            attendee.Name = model.Name;
            attendee.Email = model.Email;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Attendees), new { eventId });
        }

        [Authorize(Roles = "Organizer")]
        [HttpGet("{eventId:int}/attendees/delete/{id}")]
        public async Task<IActionResult> DeleteAttendee(int eventId, string id)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);

            if (attendee == null) return NotFound();

            ViewBag.EventId = eventId;
            return View(attendee);
        }

        [Authorize(Roles = "Organizer")]
        [HttpPost("{eventId:int}/attendees/delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAttendeeConfirmed(int eventId, string id)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);

            if (attendee == null) return NotFound();

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Attendees), new { eventId });
        }
        [Authorize(Roles = "Attendee")]
        [HttpGet("register/{id:int}")]
        public async Task<IActionResult> Register(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null)
                return NotFound();

            var userEmail = User.Identity?.Name;

            if (string.IsNullOrEmpty(userEmail))
                return Challenge();

            var alreadyRegistered = ev.Attendees.Any(a => a.Email == userEmail);
            if (alreadyRegistered)
            {
                TempData["Message"] = "You are already registered for this event.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var attendee = new Attendee
            {
                Id = Guid.NewGuid().ToString(),
                Name = userEmail,
                Email = userEmail,
                EventId = id
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            TempData["Message"] = "You have successfully registered for this event.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}