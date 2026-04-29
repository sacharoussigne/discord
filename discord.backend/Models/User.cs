namespace Discord.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Many-to-many: servers this user is a member of
    public ICollection<ServerUser> ServerUsers { get; set; } = new List<ServerUser>();
    public ICollection<Chat> Chats { get; set; } = new List<Chat>();
}