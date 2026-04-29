namespace Discord.Models;

public class ServerUser
{
    public int ServerId { get; set; }
    public Server Server { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
