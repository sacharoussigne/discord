using System.Linq.Expressions;
using Discord.Models;
using Discord.Models.DTOs;

namespace Discord.Mapping;

public static class DtoMappings
{
    public static readonly Expression<Func<User, UserDto>> UserToDto =
        u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            CreatedAt = u.CreatedAt
        };

    public static readonly Expression<Func<Server, ServerDto>> ServerToDto =
        s => new ServerDto
        {
            Id = s.Id,
            Name = s.Name,
            Image = s.Image,
            OwnerId = s.OwnerId,
            CreatedAt = s.CreatedAt,
            UpdatedAt = s.UpdatedAt
        };

    public static readonly Expression<Func<ServerCategory, ServerCategoryDto>> ServerCategoryToDto =
        c => new ServerCategoryDto
        {
            Id = c.Id,
            ServerId = c.ServerId,
            Name = c.Name,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        };

    public static readonly Expression<Func<Channel, ChannelDto>> ChannelToDto =
        ch => new ChannelDto
        {
            Id = ch.Id,
            ServerId = ch.ServerId,
            CategoryId = ch.CategoryId,
            Name = ch.Name,
            CreatedAt = ch.CreatedAt,
            UpdatedAt = ch.UpdatedAt
        };

    public static readonly Expression<Func<Chat, ChatDto>> ChatToDto =
        ch => new ChatDto
        {
            Id = ch.Id,
            ChannelId = ch.ChannelId,
            SenderId = ch.SenderId,
            SenderUsername = ch.Sender.Username,
            Content = ch.Content,
            HasBeenEdited = ch.HasBeenEdited,
            CreatedAt = ch.CreatedAt
        };
}

