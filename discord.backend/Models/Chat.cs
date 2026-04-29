namespace Discord.Models;

public class Chat
{
    public int Id { get; set; }
    public int ChannelId { get; set; }
    public int SenderId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool HasBeenEdited { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Channel Channel { get; set; } = null!;
    public User Sender { get; set; } = null!;
}

