using CargoT_Web.Domain.Entities;
using CargoT_Web.Domain.Models;
using CargoT_Web.Infrastructure.Services;
using CargoT_Web.Infrastructure.Utils;
using CargoT_Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoT_Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly CargoTContext _context;
        private readonly JwtService _jwt;

        public AuthController(CargoTContext context, JwtService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Users.AnyAsync(x => x.Email == model.Email))
            {
                ModelState.AddModelError("", "Email уже зарегистрирован");
                return View(model);
            }

            var user = new User
            {
                Email = model.Email,
                PasswordHash = PasswordHasher.Hash(model.Password),
                FirstName = model.FirstName,
                LastName = model.LastName,
                Phone = model.Phone,
                Role = Role.Driver,
                CreatedAt = DateTime.UtcNow,
                RefreshToken = string.Empty
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == model.Email);
            if (user == null || !PasswordHasher.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Неверные данные");
                return View(model);
            }

            var token = _jwt.GenerateAccessToken(user);
            var refresh = _jwt.GenerateRefreshToken();

            user.RefreshToken = refresh;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _context.SaveChangesAsync();

            Response.Cookies.Append("AccessToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddMinutes(15)
            });

            Response.Cookies.Append("RefreshToken", refresh, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return user.Role switch
            {
                Role.Admin => RedirectToAction("Index", "Admin"),
                Role.Manager => RedirectToAction("Index", "Management"),
                Role.Driver => RedirectToAction("Index", "Driving"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        [HttpGet]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AccessToken");
            Response.Cookies.Delete("RefreshToken");

            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> TryRefresh(string returnUrl = "/")
        {
            var refresh = Request.Cookies["RefreshToken"];
            if (string.IsNullOrEmpty(refresh))
                return RedirectToAction("Login");

            var user = await _context.Users.FirstOrDefaultAsync(x => x.RefreshToken == refresh);

            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
                return RedirectToAction("Login");

            var newAccess = _jwt.GenerateAccessToken(user);
            var newRefresh = _jwt.GenerateRefreshToken();

            user.RefreshToken = newRefresh;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _context.SaveChangesAsync();

            Response.Cookies.Append("AccessToken", newAccess, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddMinutes(15)
            });

            Response.Cookies.Append("RefreshToken", newRefresh, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return Redirect(returnUrl);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refresh(RefreshRequest model)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.RefreshToken == model.RefreshToken);
            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Refresh Token недействителен");
                return View(model);
            }

            var newAccess = _jwt.GenerateAccessToken(user);
            var newRefresh = _jwt.GenerateRefreshToken();

            user.RefreshToken = newRefresh;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _context.SaveChangesAsync();

            Response.Cookies.Append("AccessToken", newAccess, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddMinutes(15)
            });

            Response.Cookies.Append("RefreshToken", newRefresh, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            });

            return RedirectToAction("Index", "Home");
        }
    }
}
