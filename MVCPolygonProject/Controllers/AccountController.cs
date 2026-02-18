using System.Security.Claims;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using MVCPolygonProject.Business;
using MVCPolygonProject.Models;
using MVCPolygonProject.Models.Auth;

namespace MVCPolygonProject.Controllers;

public class AccountController : Controller
{
    private readonly AuthService _authService;

    public AccountController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        // Email normalize + var mı kontrol + insert => service
        var hash = BCrypt.Net.BCrypt.HashPassword(vm.Password);

        var (ok, error) = await _authService.RegisterAsync(vm.Email, hash);
        if (!ok)
        {
            // Servisten dönen hata mesajını Email alanına bağlayalım
            ModelState.AddModelError(nameof(vm.Email), error ?? "Kayıt yapılamadı.");
            return View(vm);
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login() => View(new LoginVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        // Kullanıcı bulma => service
        var user = await _authService.FindByEmailAsync(vm.Email);

        // Şifre doğrulama controller’da kalabilir
        if (user is null || !BCrypt.Net.BCrypt.Verify(vm.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Email veya şifre hatalı.");
            return View(vm);
        }

        // Cookie auth => controller’da kalmalı
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email)
        };

        var identity = new ClaimsIdentity(claims, "CookieAuth");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync("CookieAuth", principal);

        return RedirectToAction("Index", "Map");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("CookieAuth");
        return RedirectToAction(nameof(Login));
    }
}
