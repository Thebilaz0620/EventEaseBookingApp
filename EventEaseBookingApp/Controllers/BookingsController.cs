
using EventEaseBookingApp.Data;
using EventEaseBookingApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: BOOKINGSS
    public async Task<IActionResult> Index(string searchString, int? eventTypeId,DateTime? startDate,DateTime? endDate)    
    {
        var bookings = _context.Bookings
        .Include(b => b.Event)
        .ThenInclude(e => e.Venue)
        .Include(b => b.Event)
        .ThenInclude(e => e.EventType)
        .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            /*bookings = bookings.Where(b =>
                b.Event!.EventName.Contains(searchString));*/
            bookings = bookings.Where(b =>
            b.BookingId.ToString().Contains(searchString) ||
            b.Event!.EventName.Contains(searchString));
        }
        if (eventTypeId.HasValue)
        {
            bookings = bookings.Where(b =>
                b.Event!.EventTypeId == eventTypeId);
        }

        if (startDate.HasValue)
        {
            bookings = bookings.Where(b =>
                b.BookingDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            bookings = bookings.Where(b =>
                b.BookingDate <= endDate.Value);
        }

        ViewBag.EventTypes =
            new SelectList(
                _context.EventTypes,
                "EventTypeId",
                "TypeName");
        return View(await bookings.ToListAsync());
        //return View(await _context.Bookings.ToListAsync());
    }

    // GET: BOOKINGSS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var bookings = await _context.Bookings
            .FirstOrDefaultAsync(m => m.BookingId == id);
        if (bookings == null)
        {
            return NotFound();
        }

        return View(bookings);
    }

    // GET: BOOKINGSS/Create
    public IActionResult Create()
    {
        ViewData["EventId"] = new SelectList(
        _context.Events,
        "EventId",
        "EventName");

        return View();
    }

    // POST: BOOKINGSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("BookingId,BookingDate,EventId,Event")] Bookings bookings)
    {
        if (ModelState.IsValid)
        {
            //Validation for double booking
            var selectedEvent = await _context.Events
           .FirstOrDefaultAsync(e => e.EventId == bookings.EventId);

            if (selectedEvent != null)
            {
                bool venueAlreadyBooked = await _context.Bookings
                    .Include(b => b.Event)
                    .AnyAsync(b =>
                        b.Event!.VenueId == selectedEvent.VenueId &&
                        b.BookingDate.Date == bookings.BookingDate.Date);

                if (venueAlreadyBooked)
                {
                    ModelState.AddModelError("",
                        "This venue is already booked for the selected date.");

                    ViewData["EventId"] =
                        new SelectList(_context.Events,
                                       "EventId",
                                       "EventName",
                                       bookings.EventId);

                    return View(bookings);
                }
            }

            _context.Add(bookings);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(bookings);
    }

    // GET: BOOKINGSS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var bookings = await _context.Bookings.FindAsync(id);
        if (bookings == null)
        {
            return NotFound();
        }
        return View(bookings);
    }

    // POST: BOOKINGSS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("BookingId,BookingDate,EventId,Event")] Bookings bookings)
    {
        if (id != bookings.BookingId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(bookings);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingsExists(bookings.BookingId))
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
        return View(bookings);
    }

    // GET: BOOKINGSS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var bookings = await _context.Bookings
            .FirstOrDefaultAsync(m => m.BookingId == id);
        if (bookings == null)
        {
            return NotFound();
        }

        return View(bookings);
    }

    // POST: BOOKINGSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var bookings = await _context.Bookings.FindAsync(id);
        if (bookings != null)
        {
            _context.Bookings.Remove(bookings);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookingsExists(int? id)
    {
        return _context.Bookings.Any(e => e.BookingId == id);
    }
}
