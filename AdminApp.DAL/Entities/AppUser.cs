using Microsoft.AspNetCore.Identity;

namespace AdminApp.DAL.Entities;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    // false — не активовано або заблоковано адміністратором
    public bool IsActive { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
}
