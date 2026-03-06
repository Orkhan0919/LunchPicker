using LunchPicker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LunchPicker.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ISpinHistoryService _spinHistoryService;

        public DashboardController(ISpinHistoryService spinHistoryService)
        {
            _spinHistoryService = spinHistoryService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var stats = await _spinHistoryService.GetStatsAsync(userId.Value);
            return View(stats);
        }
    }
}
