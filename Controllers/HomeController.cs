
using Microsoft.AspNetCore.Mvc;
using ConcertWebApp.Services;
using ConcertWebApp.Models;
namespace ConcertWebApp.Controllers;

public class HomeController : Controller
{
    private readonly IConcertService _service;

    public HomeController(IConcertService service)
    {
        _service = service;
    }

    
    public async Task<IActionResult> Index([FromQuery] string? band)
    {
        var concerts = await _service.GetConcertsAsync();

        if (!string.IsNullOrEmpty(band))
        {
            concerts = concerts
                .Where(c =>
                    c.Headliner.Name.Contains(band, StringComparison.OrdinalIgnoreCase))
                    //|| (c.SupportingActs != null &&
                    //    c.SupportingActs.Any(a =>
                    //        a.Contains(band, StringComparison.OrdinalIgnoreCase))))
                .ToList();
        }

        ViewBag.SelectedBand = band;

        // Create distinct band list for dropdown
        var bands = await _service.GetBands();
        ViewBag.Bands = bands.Select(x => x.Name).ToList();

        var summaries = concerts.Select(x => new ConcertSummaryDto()
        {
            Id = x.ID,
            HeadlinerName = x.Headliner.Name,
            Date = x.Date,
            VenueName = x.Venue.Name,
            CityName = $"{x.Venue.City.Name}, {x.Venue.City.Country}"
        }).OrderByDescending(x=>x.Date);
        return View(summaries.ToList());
    }

    public async Task<IActionResult> Details(int id)
    {
        var concert = await _service.GetConcertDetailsAsync(id);

        if (concert == null)
            return NotFound();

        return View(concert);
    }

    // POST: Handle submission
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var bands = await _service.GetBands();
        ViewBag.Bands = bands
        .Select(b => new { b.Id, b.Name })
        .ToList();

        var venues = await _service.GetVenues();
        ViewBag.Venues = venues
            .Select(v => new { v.Id, v.Name })
            .ToList();

        return View();
    }

    // POST: Handle submission
    [HttpPost]
    public async Task<IActionResult> Create(CreateConcertDto dto)
    {
        if (!ModelState.IsValid)
        {
            var bands = await _service.GetBands();
            ViewBag.Bands = bands
            .Select(b => new { b.Id, b.Name })
            .ToList();

            var venues = await _service.GetVenues();
            ViewBag.Venues = venues
                .Select(v => new { v.Id, v.Name })
                .ToList();

            return View(dto);
        }

        // Save to DB
        await _service.CreateConcert(dto);

        return RedirectToAction("Index");
    }


    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var venues = await _service.GetConcertsAsync(); 
        var venue = venues.FirstOrDefault(v => v.ID == id);

        if (venue == null)
            return NotFound();

        return View(venue);
    }

    // POST: /Concerts/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ConcertDto concert)
    {
        if (!ModelState.IsValid)
            return View(concert);

        var concerts = await _service.GetConcertsAsync();
        var existingConcert = concerts.FirstOrDefault(v => v.ID == concert.ID);

        if (existingConcert == null)
            return NotFound();

        //_service.UpdateConcert(existingConcert);

        return RedirectToAction(nameof(Index));
    }
}
