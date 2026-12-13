using HabitManager.Shared.Services;
using HabitManager.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace HabitManager.WebApp.Controllers;

public class AccountController : Controller  // saģenerēja MI
{
    private IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    // GET: /Account/Register
    public async Task<IActionResult> Register(string? returnUrl = null)
    {
        if (await _authService.IsAuthenticatedAsync())
            return RedirectToAction("Index", "Habits");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterModel());
    }

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterModel model, string? returnUrl = null)
    {
        if (await _authService.IsAuthenticatedAsync())
            return RedirectToAction("Index", "Habits");

        var trimmedUsername = model.Username?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(trimmedUsername) || trimmedUsername.Length < 3 || trimmedUsername.Length > 30)
        {
            ViewBag.Error = "Username must be between 3 and 30 characters.";
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ViewBag.Error = "Password cannot be empty.";
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        try
        {
            await _authService.RegisterAsync(trimmedUsername, model.Password);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Habits");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }
    }

    // GET: /Account/Login
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        if (await _authService.IsAuthenticatedAsync())
            return RedirectToAction("Index", "Habits");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginModel());
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model, string? returnUrl = null)
    {
        if (await _authService.IsAuthenticatedAsync())
            return RedirectToAction("Index", "Habits");

        if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
        {
            ViewBag.Error = "Enter username and password.";
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        try
        {
            await _authService.LoginAsync(model.Username.Trim(), model.Password);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Habits");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return RedirectToAction("Login", "Account");
    }
}