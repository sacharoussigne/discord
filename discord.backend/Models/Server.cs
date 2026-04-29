namespace Discord.Models;

public class Server
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public int OwnerId { get; set; }

    // Server owner
    public User Owner { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Many-to-many: users who are members of this server
    public ICollection<ServerUser> ServerUsers { get; set; } = new List<ServerUser>();
    public ICollection<ServerCategory> Categories { get; set; } = new List<ServerCategory>();
    public ICollection<Channel> Channels { get; set; } = new List<Channel>();
}