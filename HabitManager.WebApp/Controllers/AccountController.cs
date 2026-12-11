using HabitManager.Shared;
using Microsoft.AspNetCore.Mvc;

namespace HabitManager.WebApp.Controllers;

public class AccountController : Controller  // saģenerēja MI
{
    private IAuthService _authService;

    public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

    // GET: /Login
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: /Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Enter username and password.";
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        try
        {
            await _authService.LoginAsync(username, password);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Habits");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }
    }

    // POST: /Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync();
        return RedirectToAction("Login", "Account");
    }
}