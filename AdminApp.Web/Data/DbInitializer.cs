using AdminApp.BLL;
using AdminApp.DAL;
using AdminApp.DAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace AdminApp.Web.Data;

// Створює базу, ролі, адміністратора і демо-користувачів
public static class DbInitializer
{
    public const string AdminEmail = "ruslan@admin.com";
    public const string AdminPassword = "Admin123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        await provider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();

        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AppRoles.Administrator, AppRoles.User })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var userManager = provider.GetRequiredService<UserManager<AppUser>>();

        // Хоча б один активний адміністратор
        var admins = await userManager.GetUsersInRoleAsync(AppRoles.Administrator);
        if (!admins.Any(a => a.IsActive))
        {
            var admin = await userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    FullName = "Руслан Гідзяк",
                    IsActive = true,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, AdminPassword);
            }
            else
            {
                admin.IsActive = true;
                await userManager.UpdateAsync(admin);
            }

            if (!await userManager.IsInRoleAsync(admin, AppRoles.Administrator))
            {
                await userManager.AddToRoleAsync(admin, AppRoles.Administrator);
            }
        }

        // Демо-користувачі
        await CreateDemoUserAsync(userManager, "taras@test.com", "Тарас Шевчук", true);
        await CreateDemoUserAsync(userManager, "olena@test.com", "Олена Коваль", false);
    }

    private static async Task CreateDemoUserAsync(UserManager<AppUser> userManager, string email, string fullName, bool active)
    {
        if (await userManager.FindByEmailAsync(email) != null)
        {
            return;
        }

        var user = new AppUser { UserName = email, Email = email, FullName = fullName, IsActive = active, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, "User123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, AppRoles.User);
        }
    }
}
