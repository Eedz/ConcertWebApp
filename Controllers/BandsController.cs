using Microsoft.AspNetCore.Mvc;
using ConcertWebApp.Services;
using ConcertWebApp.Models;
namespace ConcertWebApp.Controllers
{
    public class BandsController : Controller
    {
        private readonly IConcertService _service;

        public BandsController(IConcertService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var bands = await _service.GetBands();
            return View(bands);
        }

        public async Task<IActionResult> Details(int id)
        {
            var bands = await _service.GetBands();
            return View(bands.FirstOrDefault(x=>x.Id == id));
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
    }
}
