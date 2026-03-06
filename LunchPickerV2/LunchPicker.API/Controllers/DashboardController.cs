using LunchPicker.Application.DTOs;
using LunchPicker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LunchPicker.API.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ISpinHistoryService _spinHistoryService;
        private readonly IAuthService _authService;

        public DashboardController(ISpinHistoryService spinHistoryService, IAuthService authService)
        {
            _spinHistoryService = spinHistoryService;
            _authService = authService;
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
