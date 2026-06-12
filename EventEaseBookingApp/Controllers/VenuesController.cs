
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEaseBookingApp.Models;
using EventEaseBookingApp.Data;
using EventEaseBookingApp.Services;

public class VenuesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly BlobService _blobService;

   /* public VenuesController(ApplicationDbContext context)
    {
        _context = context;
    }*/

//Blob added
    public VenuesController(
    ApplicationDbContext context,
    BlobService blobService)
    {
        _context = context;
        _blobService = blobService;
    }

    // GET: VENUESS
    public async Task<IActionResult> Index(string searchString)    
    {
        //searching code
        var venues = from v in _context.Venues
                     select v;

        if (!string.IsNullOrEmpty(searchString))
        {
            venues = venues.Where(v =>
                v.VenueName.Contains(searchString) ||
                v.Location.Contains(searchString));
        }

        return View(await venues.ToListAsync());
    }

    // GET: VENUESS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venues = await _context.Venues
            .FirstOrDefaultAsync(m => m.VenueId == id);
        if (venues == null)
        {
            return NotFound();
        }

        return View(venues);
    }

    // GET: VENUESS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: VENUESS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("VenueId,VenueName,Location,Capacity,ImageUrl")] Venues venues, IFormFile imageFile)
    {
        if (ModelState.IsValid)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                venues.ImageUrl =
                    await _blobService.UploadFileAsync(imageFile);
            }
            _context.Add(venues);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(venues);
    }

    // GET: VENUESS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venues = await _context.Venues.FindAsync(id);
        if (venues == null)
        {
            return NotFound();
        }
        return View(venues);
    }

    // POST: VENUESS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? venueid, [Bind("VenueId,VenueName,Location,Capacity,ImageUrl")] Venues venues)
    {
        if (venueid != venues.VenueId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(venues);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VenuesExists(venues.VenueId))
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
        return View(venues);
    }

    // GET: VENUESS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venues = await _context.Venues
            .FirstOrDefaultAsync(m => m.VenueId == id);
        if (venues == null)
        {
            return NotFound();
        }

        return View(venues);
    }

    // POST: VENUESS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        //Delete prevation
        bool hasBookings = await _context.Bookings
        .Include(b => b.Event)
        .AnyAsync(b => b.Event!.VenueId == id);

        if (hasBookings)
        {
            TempData["Error"] =
                "Cannot delete this venue because it has existing bookings.";

            return RedirectToAction(nameof(Index));
        }

        var venues = await _context.Venues.FindAsync(id);
        if (venues != null)
        {
            _context.Venues.Remove(venues);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool VenuesExists(int? id)
    {
        return _context.Venues.Any(e => e.VenueId == id);
    }
}
