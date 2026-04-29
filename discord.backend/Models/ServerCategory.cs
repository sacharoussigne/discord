namespace Discord.Models;

public class ServerCategory
{
    public int Id { get; set; }
    public int ServerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Server Server { get; set; } = null!;
    public ICollection<Channel> Channels { get; set; } = new List<Channel>();
}

