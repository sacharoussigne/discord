using Microsoft.EntityFrameworkCore;
using Discord.Models;

namespace Discord.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Server> Servers { get; set; }
    public DbSet<ServerUser> ServerUsers { get; set; }
    public DbSet<ServerCategory> ServerCategories { get; set; }
    public DbSet<Channel> Channels { get; set; }
    public DbSet<Chat> Chats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ServerUser join table (many-to-many)
        modelBuilder.Entity<ServerUser>()
            .HasKey(su => new { su.ServerId, su.UserId });

        modelBuilder.Entity<ServerUser>()
            .HasOne(su => su.Server)
            .WithMany(s => s.ServerUsers)
            .HasForeignKey(su => su.ServerId);

        modelBuilder.Entity<ServerUser>()
            .HasOne(su => su.User)
            .WithMany(u => u.ServerUsers)
            .HasForeignKey(su => su.UserId);

        modelBuilder.Entity<ServerCategory>()
            .HasOne(sc => sc.Server)
            .WithMany(s => s.Categories)
            .HasForeignKey(sc => sc.ServerId);

        modelBuilder.Entity<Channel>()
            .HasOne(c => c.Server)
            .WithMany(s => s.Channels)
            .HasForeignKey(c => c.ServerId);

        modelBuilder.Entity<Channel>()
            .HasOne(c => c.Category)
            .WithMany(sc => sc.Channels)
            .HasForeignKey(c => c.CategoryId)
            .IsRequired(false);

        modelBuilder.Entity<Chat>()
            .HasOne(ch => ch.Channel)
            .WithMany(c => c.Chats)
            .HasForeignKey(ch => ch.ChannelId);

        modelBuilder.Entity<Chat>()
            .HasOne(ch => ch.Sender)
            .WithMany(u => u.Chats)
            .HasForeignKey(ch => ch.SenderId);
    }
}