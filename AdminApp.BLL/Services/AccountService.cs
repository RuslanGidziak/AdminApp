using AdminApp.BLL.Interfaces;
using AdminApp.DAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace AdminApp.BLL.Services;

public class AccountService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : IAccountService
{
    public const int FullNameMaxLength = 100;
    public const int PasswordMinLength = 6;

    public async Task<LoginResult> LoginAsync(string email, string password, bool rememberMe)
    {
        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user == null)
        {
            return LoginResult.InvalidCredentials;
        }

        var check = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (check.IsLockedOut)
        {
            return LoginResult.LockedOut;
        }

        if (!check.Succeeded)
        {
            return LoginResult.InvalidCredentials;
        }

        if (!user.IsActive)
        {
            return LoginResult.NotActive;
        }

        await signInManager.SignInAsync(user, rememberMe);
        return LoginResult.Success;
    }

    public async Task RegisterAsync(string email, string fullName, string password)
    {
        var user = new AppUser
        {
            UserName = email.Trim(),
            Email = email.Trim(),
            FullName = fullName.Trim(),
            IsActive = false
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new BusinessRuleException(result.Errors.Select(e => e.Description));
        }

        await userManager.AddToRoleAsync(user, AppRoles.User);
    }

    public Task LogoutAsync()
    {
        return signInManager.SignOutAsync();
    }
}
