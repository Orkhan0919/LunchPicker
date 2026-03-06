using LunchPicker.Application.DTOs;
using LunchPicker.Application.Interfaces;
using LunchPicker.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LunchPicker.Web.Controllers
{
    public class WheelController : Controller
    {
        private readonly IDecisionEngine _decisionEngine;

        public WheelController(IDecisionEngine decisionEngine)
        {
            _decisionEngine = decisionEngine ?? throw new ArgumentNullException(nameof(decisionEngine));
        }

        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            try
            {
                var segments = await _decisionEngine.GetWheelSegmentsAsync(userId.Value, MealType.Lunch);
                return View(segments);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error loading wheel: {ex.Message}";
                return View(new List<WheelSegmentDto>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Spin()
        {
            try
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                if (userId == null)
                {
                    return Json(new { success = false, message = "Not logged in" });
                }

                // Request body'yi oku
                using var reader = new StreamReader(Request.Body);
                var body = await reader.ReadToEndAsync();
                
                if (string.IsNullOrEmpty(body))
                {
                    return Json(new { success = false, message = "Empty request body" });
                }

                // Custom options for enum handling
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() } // Enum'ları string olarak oku
                };

                var request = JsonSerializer.Deserialize<SpinRequest>(body, options);

                if (request == null)
                {
                    return Json(new { success = false, message = "Invalid request format" });
                }

                var result = await _decisionEngine.SpinAsync(userId.Value, request.MealType);
                
                return Json(new { success = true, data = result });
            }
            catch (JsonException ex)
            {
                return Json(new { success = false, message = $"JSON parse error: {ex.Message}" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class SpinRequest
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MealType MealType { get; set; } = MealType.Lunch;
    }
}
