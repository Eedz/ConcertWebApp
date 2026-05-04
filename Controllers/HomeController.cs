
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
        var bands = concerts
            .Select(c => c.Headliner.Name)
            .Distinct()
            .OrderBy(b => b)
            .ToList();

        ViewBag.Bands = bands;
        var summaries = concerts.Select(x => new ConcertSummaryDto()
        {
            Id = x.ID,
            HeadlinerName = x.Headliner.Name,
            Date = x.Date,
            CityName = $"{x.Venue.City.Name}, {x.Venue.City.Country}"
        });
        return View(summaries.ToList());
    }

    public async Task<IActionResult> Details(int id)
    {
        var concert = await _service.GetConcertDetailsAsync(id);

        if (concert == null)
            return NotFound();

        return View(concert);
    }
}
