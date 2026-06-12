
using EventEaseBookingApp.Data;
using EventEaseBookingApp.Models;
using EventEaseBookingApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class EventsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly BlobService _blobService;
    /* public EventsController(ApplicationDbContext context)
     {
         _context = context;

     }*/

    //Blob added
    public EventsController(
    ApplicationDbContext context,
    BlobService blobService)
    {
        _context = context;
        _blobService = blobService;
    }

    // GET: EVENTSS
    public async Task<IActionResult> Index(string searchString)    
    {
        // search filter
        var events = _context.Events
        .Include(e => e.Venue)
        .Include(e => e.EventType)
        .AsQueryable();

        ViewData["EventTypeId"] = new SelectList(
        _context.EventTypes,
        "EventTypeId",
        "TypeName");


        ViewData["EventTypeId"] = new SelectList(
         _context.EventTypes,
         "EventTypeId",
         "TypeName");

        if (!string.IsNullOrEmpty(searchString))
        {
            events = events.Where(e =>
                e.EventName.Contains(searchString) ||
                e.Description.Contains(searchString));
        }

        return View(await events.ToListAsync());
       //return View(await _context.Events.ToListAsync());
    }

    // GET: EVENTSS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var events = await _context.Events
            .FirstOrDefaultAsync(m => m.EventId == id);
        if (events == null)
        {
            return NotFound();
        }

        return View(events);
    }

    // GET: EVENTSS/Create
    public IActionResult Create()
    {
        ViewData["VenueId"] = new SelectList(
        _context.Venues,
        "VenueId",
        "VenueName");

        ViewData["EventTypeId"] = new SelectList(
        _context.EventTypes,
        "EventTypeId",
        "TypeName");


        return View();
    }

    // POST: EVENTSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EventId,EventName,EventDate,Description,ImageUrl,VenueId,Venue,EventTypeId")] Events events, IFormFile imageFile)
    {
        if (ModelState.IsValid)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    events.ImageUrl =
                        await _blobService.UploadFileAsync(imageFile);
                }
            }

                _context.Add(events);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["VenueId"] = new SelectList(
        _context.Venues,
         "VenueId",
         "VenueName",
         events.VenueId);

        ViewData["EventTypeId"] = new SelectList(
        _context.EventTypes,
        "EventTypeId",
        "TypeName",
         events.EventTypeId);

        return View(events);
    }

    // GET: EVENTSS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var events = await _context.Events.FindAsync(id);
        if (events == null)
        {
            return NotFound();
        }
        return View(events);
    }

    // POST: EVENTSS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("EventId,EventName,EventDate,Description,ImageUrl,VenueId,Venue")] Events events)
    {
        if (id != events.EventId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(events);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EventsExists(events.EventId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(events);
    }

    // GET: EVENTSS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var events = await _context.Events
            .FirstOrDefaultAsync(m => m.EventId == id);
        if (events == null)
        {
            return NotFound();
        }

        return View(events);
    }

    // POST: EVENTSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        //Delete prevation
        bool hasBookings = await _context.Bookings
        .AnyAsync(b => b.EventId == id);

        if (hasBookings)
        {
            TempData["Error"] =
                "Cannot delete this event because it has existing bookings.";

            return RedirectToAction(nameof(Index));
        }

        var events = await _context.Events.FindAsync(id);
        if (events != null)
        {
            _context.Events.Remove(events);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool EventsExists(int? id)
    {
        return _context.Events.Any(e => e.EventId == id);
    }
}
