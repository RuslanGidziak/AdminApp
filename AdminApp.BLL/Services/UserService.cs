using AdminApp.BLL.DTO;
using AdminApp.BLL.Interfaces;
using AdminApp.DAL.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AdminApp.BLL.Services;

// Бізнес-логіка ролі Administrator
public class UserService(UserManager<AppUser> userManager, IMapper mapper) : IUserService
{
    public async Task<List<UserDto>> GetUsersAsync(UserQueryDto query, CancellationToken cancellationToken = default)
    {
        IQueryable<AppUser> users = userManager.Users;

        // Пошук
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            users = users.Where(u => (u.Email != null && u.Email.Contains(search)) || u.FullName.Contains(search));
        }

        // Фільтр за статусом
        users = query.Status switch
        {
            UserStatusFilter.Active => users.Where(u => u.IsActive),
            UserStatusFilter.Blocked => users.Where(u => !u.IsActive),
            _ => users
        };

        // Сортування
        users = query.SortBy switch
        {
            UserSortField.FullName => query.Descending ? users.OrderByDescending(u => u.FullName) : users.OrderBy(u => u.FullName),
            UserSortField.RegisteredAt => query.Descending ? users.OrderByDescending(u => u.RegisteredAt) : users.OrderBy(u => u.RegisteredAt),
            UserSortField.IsActive => query.Descending ? users.OrderByDescending(u => u.IsActive) : users.OrderBy(u => u.IsActive),
            _ => query.Descending ? users.OrderByDescending(u => u.Email) : users.OrderBy(u => u.Email)
        };

        var list = await users.ToListAsync(cancellationToken);
        var adminIds = (await userManager.GetUsersInRoleAsync(AppRoles.Administrator)).Select(a => a.Id).ToHashSet();

        var result = mapper.Map<List<UserDto>>(list);
        foreach (var user in result)
        {
            user.IsAdmin = adminIds.Contains(user.Id);
        }

        return result;
    }

    public async Task<bool> ActivateAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        if (user.IsActive)
        {
            throw new BusinessRuleException("Обліковий запис уже активний.");
        }

        user.IsActive = true;
        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        EnsureSucceeded(await userManager.UpdateAsync(user));
        return true;
    }

    public async Task<bool> BlockAsync(string userId, string currentUserId)
    {
        if (userId == currentUserId)
        {
            throw new BusinessRuleException("Не можна заблокувати власний обліковий запис.");
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return false;
        }

        if (!user.IsActive)
        {
            throw new BusinessRuleException("Обліковий запис уже заблоковано.");
        }

        // Хоча б один адмін має залишитися
        if (await IsLastActiveAdminAsync(user))
        {
            throw new BusinessRuleException("У системі має залишитися хоча б один активний адміністратор.");
        }

        user.IsActive = false;
        EnsureSucceeded(await userManager.UpdateAsync(user));
        await userManager.UpdateSecurityStampAsync(user);
        return true;
    }

    private async Task<bool> IsLastActiveAdminAsync(AppUser user)
    {
        if (!await userManager.IsInRoleAsync(user, AppRoles.Administrator))
        {
            return false;
        }

        var admins = await userManager.GetUsersInRoleAsync(AppRoles.Administrator);
        return admins.Count(a => a.IsActive) <= 1;
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new BusinessRuleException(result.Errors.Select(e => e.Description));
        }
    }
}
