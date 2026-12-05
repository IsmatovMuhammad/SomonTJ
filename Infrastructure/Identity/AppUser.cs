using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity;

public class AppUser : IdentityUser
{
    public int Id { get; set; }
    public string? FullName { get; set; }
}
