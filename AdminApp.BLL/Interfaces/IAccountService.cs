namespace AdminApp.BLL.Interfaces;

public enum LoginResult
{
    Success,
    InvalidCredentials,
    NotActive,
    LockedOut
}

public interface IAccountService
{
    Task<LoginResult> LoginAsync(string email, string password, bool rememberMe);
    Task RegisterAsync(string email, string fullName, string password);
    Task LogoutAsync();
}
