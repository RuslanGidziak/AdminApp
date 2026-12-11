using AdminApp.BLL.DTO;

namespace AdminApp.BLL.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> GetUsersAsync(UserQueryDto query, CancellationToken cancellationToken = default);
    Task<bool> ActivateAsync(string userId);
    Task<bool> BlockAsync(string userId, string currentUserId);
}
