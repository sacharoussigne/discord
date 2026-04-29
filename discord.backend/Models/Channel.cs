namespace Discord.Models;

public class Channel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ServerId { get; set; }
    public int? CategoryId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Server Server { get; set; } = null!;
    public ServerCategory? Category { get; set; }
    public ICollection<Chat> Chats { get; set; } = new List<Chat>();
}

