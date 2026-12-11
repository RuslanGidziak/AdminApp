using AdminApp.BLL;
using AdminApp.BLL.Interfaces;
using AdminApp.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminApp.Web.Controllers;

public class AccountController(IAccountService accountService, ILogger<AccountController> logger) : Controller
{
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await accountService.LoginAsync(model.Email, model.Password, model.RememberMe);
        switch (result)
        {
            case LoginResult.Success:
                logger.LogInformation("User {Email} signed in", model.Email);
                if (Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl!);
                }
                return RedirectToAction(nameof(HomeController.Index), "Home");

            case LoginResult.NotActive:
                logger.LogWarning("Sign-in attempt to inactive account {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Обліковий запис заблоковано або ще не активовано адміністратором.");
                break;

            case LoginResult.LockedOut:
                logger.LogWarning("Account {Email} is locked out", model.Email);
                ModelState.AddModelError(string.Empty, "Забагато невдалих спроб. Спробуйте через 5 хвилин.");
                break;

            default:
                logger.LogWarning("Failed login attempt for {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Неправильний email або пароль.");
                break;
        }

        return View(model);
    }

    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await accountService.RegisterAsync(model.Email, model.FullName, model.Password);
                logger.LogInformation("User {Email} registered", model.Email);
                TempData["StatusMessage"] = "Реєстрація успішна. Увійти можна після активації адміністратором.";
                return RedirectToAction(nameof(Login));
            }
            catch (BusinessRuleException ex)
            {
                foreach (var error in ex.Errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
            }
        }

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        logger.LogInformation("User {User} signed out", User.Identity?.Name);
        await accountService.LogoutAsync();
        return RedirectToAction(nameof(HomeController.Index), "Home");
    }

    // Користувач без ролі Administrator: записуємо спробу в журнал
    public IActionResult AccessDenied(string? returnUrl)
    {
        logger.LogWarning("Access denied: user {User} without required role tried to open {Path}",
            User.Identity?.Name ?? "anonymous", returnUrl);

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }
}
