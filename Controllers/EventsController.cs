using Assignment1_EventSignup.Data;  
using Assignment1_EventSignup.Models; 
using Assignment1_EventSignup.Services;  
using Assignment1_EventSignup.ViewModels;  
using Microsoft.AspNetCore.Mvc;  
using Microsoft.EntityFrameworkCore;  

namespace Assignment1_EventSignup.Controllers
{
    [Route("events")]  
    public class EventsController : Controller
    {
        private readonly EventManagerContext _context;  // Database context
        private readonly BlobService _blobService;  // Service for file upload

        
        public EventsController(EventManagerContext context, BlobService blobService)
        {
            _context = context;
            _blobService = blobService;
        }

        [HttpGet("")]  // GET: /events
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events.ToListAsync();  // Get all events
            return View(events);  // Pass to view
        }

        [HttpGet("details/{id:int}")]  // GET: /events/details/1
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)  // Load attendees also
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();  // If event not found

            return View(ev);  // Send event to view
        }

        [HttpGet("create")]  // GET: create page
        public IActionResult Create()
        {
            return View(new EventCreateEditViewModel
            {
                Date = DateTime.Now  // Default date
            });
        }

        [HttpPost("create")]  // POST: create event
        [ValidateAntiForgeryToken]  // Security token
        public async Task<IActionResult> Create(EventCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);  // Return if validation fails

            // Upload image using Blob service
            string? bannerUrl = await _blobService.UploadFileAsync(model.BannerImage);

            // Create Event object
            var ev = new Event
            {
                Title = model.Title,
                Description = model.Description,
                Date = model.Date,
                Location = model.Location,
                BannerUrl = bannerUrl ?? ""
            };

            _context.Events.Add(ev);  // Add to DB
            await _context.SaveChangesAsync();  // Save changes

            return RedirectToAction(nameof(Index));  // Redirect to list
        }

        [HttpGet("edit/{id:int}")]  // GET: edit page
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            // Map Event to ViewModel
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

        [HttpPost("edit/{id:int}")]  // POST: update event
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EventCreateEditViewModel model)
        {
            if (id != model.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();

            // Update fields
            ev.Title = model.Title;
            ev.Description = model.Description;
            ev.Date = model.Date;
            ev.Location = model.Location;

            // If new image uploaded
            if (model.BannerImage != null)
            {
                var bannerUrl = await _blobService.UploadFileAsync(model.BannerImage);
                if (!string.IsNullOrEmpty(bannerUrl))
                {
                    ev.BannerUrl = bannerUrl;
                }
            }

            await _context.SaveChangesAsync();  // Save updates
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("delete/{id:int}")]  // GET: confirm delete
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();

            return View(ev);
        }

        [HttpPost("delete/{id:int}")]  // POST: delete event
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)  // Include attendees
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            _context.Attendees.RemoveRange(ev.Attendees);  // Delete related attendees
            _context.Events.Remove(ev);  // Delete event

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("{eventId:int}/attendees")]  // GET attendees list
        public async Task<IActionResult> Attendees(int eventId)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (ev == null) return NotFound();

            return View(ev);
        }

        [HttpGet("{eventId:int}/attendees/create")]  // GET create attendee
        public async Task<IActionResult> CreateAttendee(int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId);
            if (ev == null) return NotFound();

            ViewBag.EventId = ev.Id;  // Pass eventId to view
            ViewBag.EventTitle = ev.Title;  // Pass title
            return View(new Attendee());
        }

        [HttpPost("{eventId:int}/attendees/create")]  // POST create attendee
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

            attendee.Id = Guid.NewGuid().ToString();  // Generate unique Id
            attendee.EventId = eventId;  // Link to event

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Attendees), new { eventId });
        }

        [HttpGet("{eventId:int}/attendees/edit/{id}")]  // GET edit attendee
        public async Task<IActionResult> EditAttendee(int eventId, string id)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);

            if (attendee == null) return NotFound();

            ViewBag.EventId = eventId;
            return View(attendee);
        }

        [HttpPost("{eventId:int}/attendees/edit/{id}")]  // POST update attendee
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

            attendee.Name = model.Name;  // Update name
            attendee.Email = model.Email;  // Update email

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Attendees), new { eventId });
        }

        [HttpGet("{eventId:int}/attendees/delete/{id}")]  // GET delete attendee
        public async Task<IActionResult> DeleteAttendee(int eventId, string id)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);

            if (attendee == null) return NotFound();

            ViewBag.EventId = eventId;
            return View(attendee);
        }

        [HttpPost("{eventId:int}/attendees/delete/{id}")]  // POST delete attendee
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAttendeeConfirmed(int eventId, string id)
        {
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.Id == id && a.EventId == eventId);

            if (attendee == null) return NotFound();

            _context.Attendees.Remove(attendee);  // Remove attendee
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Attendees), new { eventId });
        }
    }
}