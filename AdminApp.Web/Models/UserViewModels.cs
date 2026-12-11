using System.ComponentModel.DataAnnotations;
using AdminApp.BLL.DTO;

namespace AdminApp.Web.Models;

public class UserDisplayViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsAdmin { get; set; }
    public DateTime RegisteredAt { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
}

public class UsersFilterViewModel
{
    [StringLength(100, ErrorMessage = "Пошуковий запит не довший за {1} символів.")]
    public string? Search { get; set; }

    public UserStatusFilter Status { get; set; } = UserStatusFilter.All;
    public UserSortField SortBy { get; set; } = UserSortField.Email;
    public bool Descending { get; set; }
}

public class UserIndexViewModel
{
    public UsersFilterViewModel Filter { get; set; } = new();
    public List<UserDisplayViewModel> Users { get; set; } = [];
    public string CurrentUserId { get; set; } = string.Empty;
}
