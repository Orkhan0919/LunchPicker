using LunchPicker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LunchPicker.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISpinHistoryService _statsService;

        public HomeController(ISpinHistoryService statsService)
        {
            _statsService = statsService;
        }

        public async Task<IActionResult> Index()
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 2;
            var stats = await _statsService.GetStatsAsync(userId);
            return View(stats);
        }
    }
}