using System.Security.Claims;
using AdminApp.BLL;
using AdminApp.BLL.DTO;
using AdminApp.BLL.Interfaces;
using AdminApp.Web.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminApp.Web.Controllers;

// Авторизація: лише роль Administrator
[Authorize(Roles = AppRoles.Administrator)]
public class AdminController(IUserService userService, IMapper mapper, ILogger<AdminController> logger) : Controller
{
    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public async Task<IActionResult> Index(UsersFilterViewModel filter, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            filter.Search = null;
        }

        var users = await userService.GetUsersAsync(mapper.Map<UserQueryDto>(filter), cancellationToken);

        var model = new UserIndexViewModel
        {
            Filter = filter,
            Users = mapper.Map<List<UserDisplayViewModel>>(users),
            CurrentUserId = CurrentUserId
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(string id)
    {
        try
        {
            if (!await userService.ActivateAsync(id))
            {
                return NotFound();
            }

            logger.LogInformation("User {UserId} activated by {Admin}", id, User.Identity?.Name);
            TempData["StatusMessage"] = "Обліковий запис активовано.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Block(string id)
    {
        try
        {
            if (!await userService.BlockAsync(id, CurrentUserId))
            {
                return NotFound();
            }

            logger.LogInformation("User {UserId} blocked by {Admin}", id, User.Identity?.Name);
            TempData["StatusMessage"] = "Обліковий запис заблоковано.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
