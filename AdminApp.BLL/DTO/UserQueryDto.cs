using System.ComponentModel.DataAnnotations;

namespace AdminApp.BLL.DTO;

public enum UserSortField
{
    [Display(Name = "Email")] Email,
    [Display(Name = "ПІБ")] FullName,
    [Display(Name = "Дата реєстрації")] RegisteredAt,
    [Display(Name = "Статус")] IsActive
}

public enum UserStatusFilter
{
    [Display(Name = "Усі")] All,
    [Display(Name = "Активні")] Active,
    [Display(Name = "Заблоковані")] Blocked
}

public class UserQueryDto
{
    public string? Search { get; set; }
    public UserStatusFilter Status { get; set; } = UserStatusFilter.All;
    public UserSortField SortBy { get; set; } = UserSortField.Email;
    public bool Descending { get; set; }
}
