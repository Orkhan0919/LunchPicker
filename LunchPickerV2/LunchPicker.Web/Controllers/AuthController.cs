using LunchPicker.Application.DTOs;
using LunchPicker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LunchPicker.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Eğer zaten giriş yapmışsa Dashboard'a yönlendir
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (result == null)
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            // Kullanıcı aktif değilse
            if (!result.IsActive)
            {
                ViewBag.Error = "Your account is deactivated";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", result.UserId);
            HttpContext.Session.SetString("Username", result.Username);
            HttpContext.Session.SetString("UserRole", result.Role.ToString());

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register()
        {
            // Eğer zaten giriş yapmışsa Dashboard'a yönlendir
            if (HttpContext.Session.GetInt32("UserId") != null)
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);
                
                HttpContext.Session.SetInt32("UserId", result.UserId);
                HttpContext.Session.SetString("Username", result.Username);
                HttpContext.Session.SetString("UserRole", result.Role.ToString());

                return RedirectToAction("Index", "Dashboard");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
