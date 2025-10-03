// COMMIT: trim search boxes just in case
using System.Security.Claims;
using EmanApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmanApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IMemberRepository _repo;
        public AdminController(IMemberRepository repo) => _repo = repo;

        [HttpGet]
        public IActionResult Login(string? error = null)
        {
            ViewBag.Error = error;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (username == "admin" && password == "password123")
            {
                var claims = new List<Claim> { new Claim(ClaimTypes.Name, username) };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                return RedirectToAction("Dashboard");
            }
            return RedirectToAction("Login", new { error = "Invalid credentials." });
        }

        [Authorize]
        public IActionResult Dashboard() => View();

        [Authorize]
        public IActionResult Members() => View(_repo.GetAllMembers());

        [Authorize, HttpGet]
        public IActionResult Search() => View();

        [Authorize, HttpPost]
        public IActionResult Search(string? email, string? phone)
        {
            Member? found = null;
            if (!string.IsNullOrWhiteSpace(email))
                found = _repo.FindByEmail(email.Trim());
            else if (!string.IsNullOrWhiteSpace(phone))
                found = _repo.FindByPhone(phone.Trim());

            return View("SearchResult", found);
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}

