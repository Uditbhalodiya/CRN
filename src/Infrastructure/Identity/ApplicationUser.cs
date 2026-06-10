using System.Collections.Generic;

namespace Infrastructure.Identity;

public class ApplicationUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // e.g. Admin, User
    public List<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
