using Microsoft.AspNetCore.Identity;

namespace UserLoginSystem.Data;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}