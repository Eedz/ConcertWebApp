using Microsoft.AspNetCore.Mvc;
using ConcertWebApp.Models;
using ConcertWebApp.Services;
namespace YourProject.Controllers;

public class VenuesController : Controller
{
    
    private readonly IConcertService _concertService;

    public VenuesController(IConcertService concertService)
    {
        _concertService = concertService;
    }

    public async Task<IActionResult> Index()
    {
        var venues = await _concertService.GetVenues();
        return View(venues);
    }

    public async Task<IActionResult> Details(int id)
    {
        var venues = await _concertService.GetVenues();
        var venue = venues.FirstOrDefault(v => v.Id == id);
        if (venue == null)
            return NotFound();

        return View(venue);
    }

    // POST: /Venues/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new VenueDto());
    }

    // POST: /Venues/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(VenueDto venue)
    {
        if (!ModelState.IsValid)
            return View(venue);

        //_concertService.AddVenue(venue);

        return RedirectToAction(nameof(Index));
    }

    // GET: /Venues/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var venues = await _concertService.GetVenues();
        var venue = venues.FirstOrDefault(v => v.Id == id);

        if (venue == null)
            return NotFound();

        return View(venue);
    }

    // POST: /Venues/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(VenueDto venue)
    {
        if (!ModelState.IsValid)
            return View(venue);

        var venues = await _concertService.GetVenues();
        var existingVenue = venues.FirstOrDefault(v => v.Id == venue.Id);

        if (existingVenue == null)
            return NotFound();

        //_concertService.UpdateVenue(venue);   

        return RedirectToAction(nameof(Index));
    }
}