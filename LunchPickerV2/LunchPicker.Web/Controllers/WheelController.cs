using LunchPicker.Application.Interfaces;
using LunchPicker.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LunchPicker.Web.Controllers
{
    public class WheelController : Controller
    {
        private readonly IDecisionEngine _engine;

        public WheelController(IDecisionEngine engine)
        {
            _engine = engine;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Spin([FromBody] SpinRequest request)
        {
            try
            {
                int userId = HttpContext.Session.GetInt32("UserId") ?? 2;
                var mealType = Enum.TryParse<MealType>(request.MealType, out var mt) ? mt : MealType.Lunch;

                var result = await _engine.SpinAsync(userId, mealType);
                await _engine.RecordSpinAsync(userId, result.FoodId, result.RestaurantId, mealType, true);

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class SpinRequest
        {
            public string MealType { get; set; } = "Lunch";
        }
    }
}