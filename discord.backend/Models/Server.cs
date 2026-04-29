namespace Discord.Models;

public class Server
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public int OwnerId { get; set; }

    // Propriétaire du serveur
    public User Owner { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Relation n-n : les utilisateurs membres de ce serveur
    public ICollection<ServerUser> ServerUsers { get; set; } = new List<ServerUser>();
    public ICollection<ServerCategory> Categories { get; set; } = new List<ServerCategory>();
    public ICollection<Channel> Channels { get; set; } = new List<Channel>();
}