using System.ComponentModel.DataAnnotations;
using AdminApp.BLL.Services;

namespace AdminApp.Web.Models;

public class LoginViewModel
{
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Введіть email.")]
    [EmailAddress(ErrorMessage = "Некоректний email.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Пароль")]
    [Required(ErrorMessage = "Введіть пароль.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Запам'ятати мене")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Display(Name = "Email")]
    [Required(ErrorMessage = "Введіть email.")]
    [EmailAddress(ErrorMessage = "Некоректний email.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "ПІБ")]
    [Required(ErrorMessage = "Введіть ПІБ.")]
    [StringLength(AccountService.FullNameMaxLength, MinimumLength = 2, ErrorMessage = "ПІБ має містити від {2} до {1} символів.")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Пароль")]
    [Required(ErrorMessage = "Введіть пароль.")]
    [StringLength(100, MinimumLength = AccountService.PasswordMinLength, ErrorMessage = "Пароль має містити від {2} до {1} символів.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Повторіть пароль")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Паролі не збігаються.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
