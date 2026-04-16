using Assignment1_EventSignup.Data;
using Assignment1_EventSignup.Hubs;
using Assignment1_EventSignup.Models;
using Assignment1_EventSignup.Services;
using Assignment1_EventSignup.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment1_EventSignup.Controllers
{
    [Authorize]
    [Route("events")]
    public class EventsController : Controller
    {
        private readonly EventManagerContext _context;
        private readonly BlobService _blobService;
        private readonly IHubContext<EventHub> _hubContext;

        public EventsController(
            EventManagerContext context,
            BlobService blobService,
            IHubContext<EventHub> hubContext)
        {
            _context = context;
            _blobService = blobService;
            _hubContext = hubContext;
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

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!string.IsNullOrEmpty(userId))
            {
                ViewBag.IsRegistered = ev.Attendees.Any(a => a.UserId == userId);
            }
            else
            {
                ViewBag.IsRegistered = false;
            }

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
            var organizerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var ev = new Event
            {
                Title = model.Title,
                Description = model.Description,
                Date = model.Date,
                Location = model.Location,
                BannerUrl = bannerUrl ?? "",
                OrganizerUserId = organizerUserId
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

            var updatedAttendees = await _context.Attendees
                .Where(a => a.EventId == eventId)
                .Select(a => new { a.Name, a.Email })
                .ToListAsync();

            await _hubContext.Clients.Group($"event-{eventId}")
                .SendAsync("AttendeeUpdated", updatedAttendees.Count, updatedAttendees);

            if (!string.IsNullOrEmpty(ev.OrganizerUserId))
            {
                await _hubContext.Clients.User(ev.OrganizerUserId)
                    .SendAsync("OrganizerNotification",
                        $"{attendee.Email} was added to your {ev.Title} event.");
            }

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

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.Identity?.Name;

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userEmail))
                return Challenge();

            var alreadyRegistered = ev.Attendees.Any(a => a.UserId == userId);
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
                UserId = userId,
                EventId = id
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            var updatedAttendees = await _context.Attendees
                .Where(a => a.EventId == id)
                .Select(a => new { a.Name, a.Email })
                .ToListAsync();

            await _hubContext.Clients.Group($"event-{id}")
                .SendAsync("AttendeeUpdated", updatedAttendees.Count, updatedAttendees);

            if (!string.IsNullOrEmpty(ev.OrganizerUserId))
            {
                await _hubContext.Clients.User(ev.OrganizerUserId)
                    .SendAsync("OrganizerNotification",
                        $"{userEmail} just registered for your {ev.Title}.");
            }

            TempData["Message"] = "You have successfully registered for this event.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize]
        [HttpPost("unregister/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unregister(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.EventId == id && a.UserId == userId);

            if (attendee == null)
            {
                TempData["Message"] = "You are not registered for this event.";
                return RedirectToAction(nameof(Details), new { id });
            }

            _context.Attendees.Remove(attendee);
            await _context.SaveChangesAsync();

            var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);

            var updatedAttendees = await _context.Attendees
                .Where(a => a.EventId == id)
                .Select(a => new { a.Name, a.Email })
                .ToListAsync();

            await _hubContext.Clients.Group($"event-{id}")
                .SendAsync("AttendeeUpdated", updatedAttendees.Count, updatedAttendees);

            if (ev != null && !string.IsNullOrEmpty(ev.OrganizerUserId))
            {
                await _hubContext.Clients.User(ev.OrganizerUserId)
                    .SendAsync("OrganizerNotification",
                        $"{User.Identity?.Name} unregistered from your {ev.Title}.");
            }

            TempData["Message"] = "You have successfully unregistered from this event.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}