using Discord.Data;
using Discord.Models;
using Discord.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Discord.Services;

public class ServerService : IServerService
{
    private readonly AppDbContext _context;

    public ServerService(AppDbContext context)
    {
        _context = context;
    }

    private async Task<bool> IsUserMemberOfServerAsync(int serverId, int userId)
    {
        return await _context.Servers
            .AnyAsync(s =>
                s.Id == serverId &&
                (s.OwnerId == userId || s.ServerUsers.Any(su => su.UserId == userId)));
    }

    private async Task<bool> IsUserOwnerOfServerAsync(int serverId, int userId)
    {
        return await _context.Servers
            .AnyAsync(s => s.Id == serverId && s.OwnerId == userId);
    }

    public async Task<IEnumerable<ServerDto>> GetServersForUserAsync(int userId)
    {
        return await _context.Servers
            .Where(s =>
                s.OwnerId == userId ||
                s.ServerUsers.Any(su => su.UserId == userId))
            .OrderBy(s => s.Name)
            .Select(s => new ServerDto
            {
                Id = s.Id,
                Name = s.Name,
                OwnerId = s.OwnerId,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<ServerDto?> GetServerByIdAsync(int serverId, int userId)
    {
        var server = await _context.Servers
            .FirstOrDefaultAsync(s => s.Id == serverId && s.OwnerId == userId);

        if (server == null)
        {
            return null;
        }

        return new ServerDto
        {
            Id = server.Id,
            Name = server.Name,
            OwnerId = server.OwnerId,
            CreatedAt = server.CreatedAt,
            UpdatedAt = server.UpdatedAt
        };
    }

    public async Task<ServerDto> CreateServerAsync(CreateServerDto dto, int ownerId)
    {
        var server = new Server
        {
            Name = dto.Name,
            OwnerId = ownerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Servers.Add(server);

        // Le propriétaire est aussi membre du serveur
        _context.ServerUsers.Add(new ServerUser
        {
            Server = server,
            UserId = ownerId,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return new ServerDto
        {
            Id = server.Id,
            Name = server.Name,
            OwnerId = server.OwnerId,
            CreatedAt = server.CreatedAt,
            UpdatedAt = server.UpdatedAt
        };
    }

    public async Task<ServerDto?> UpdateServerAsync(int serverId, UpdateServerDto dto, int userId)
    {
        var server = await _context.Servers
            .FirstOrDefaultAsync(s => s.Id == serverId && s.OwnerId == userId);

        if (server == null)
        {
            return null;
        }

        server.Name = dto.Name;
        server.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ServerDto
        {
            Id = server.Id,
            Name = server.Name,
            OwnerId = server.OwnerId,
            CreatedAt = server.CreatedAt,
            UpdatedAt = server.UpdatedAt
        };
    }

    public async Task<bool> DeleteServerAsync(int serverId, int userId)
    {
        var server = await _context.Servers
            .Include(s => s.ServerUsers)
            .FirstOrDefaultAsync(s => s.Id == serverId && s.OwnerId == userId);

        if (server == null)
        {
            return false;
        }

        // Supprimer les liens ServerUser puis le serveur
        _context.ServerUsers.RemoveRange(server.ServerUsers);
        _context.Servers.Remove(server);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ServerCategoryDto>> GetCategoriesForServerAsync(int serverId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return Enumerable.Empty<ServerCategoryDto>();
        }

        return await _context.ServerCategories
            .Where(c => c.ServerId == serverId)
            .OrderBy(c => c.Name)
            .Select(c => new ServerCategoryDto
            {
                Id = c.Id,
                ServerId = c.ServerId,
                Name = c.Name,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<ServerCategoryDto?> GetCategoryByIdAsync(int serverId, int categoryId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return null;
        }

        var category = await _context.ServerCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            return null;
        }

        return new ServerCategoryDto
        {
            Id = category.Id,
            ServerId = category.ServerId,
            Name = category.Name,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }

    public async Task<ServerCategoryDto?> CreateCategoryAsync(int serverId, CreateServerCategoryDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            return null;
        }

        var category = new ServerCategory
        {
            ServerId = serverId,
            Name = dto.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.ServerCategories.Add(category);
        await _context.SaveChangesAsync();

        return new ServerCategoryDto
        {
            Id = category.Id,
            ServerId = category.ServerId,
            Name = category.Name,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }

    public async Task<ServerCategoryDto?> UpdateCategoryAsync(int serverId, int categoryId, UpdateServerCategoryDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            return null;
        }

        var category = await _context.ServerCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            return null;
        }

        category.Name = dto.Name;
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ServerCategoryDto
        {
            Id = category.Id,
            ServerId = category.ServerId,
            Name = category.Name,
            CreatedAt = category.CreatedAt,
            UpdatedAt = category.UpdatedAt
        };
    }

    public async Task<bool> DeleteCategoryAsync(int serverId, int categoryId, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            return false;
        }

        var category = await _context.ServerCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            return false;
        }

        _context.ServerCategories.Remove(category);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ChannelDto>> GetChannelsForServerAsync(int serverId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return Enumerable.Empty<ChannelDto>();
        }

        return await _context.Channels
            .Where(ch => ch.ServerId == serverId)
            .OrderBy(ch => ch.Name)
            .Select(ch => new ChannelDto
            {
                Id = ch.Id,
                ServerId = ch.ServerId,
                CategoryId = ch.CategoryId,
                Name = ch.Name,
                CreatedAt = ch.CreatedAt,
                UpdatedAt = ch.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<ChannelDto?> GetChannelByIdAsync(int serverId, int channelId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return null;
        }

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            return null;
        }

        return new ChannelDto
        {
            Id = channel.Id,
            ServerId = channel.ServerId,
            CategoryId = channel.CategoryId,
            Name = channel.Name,
            CreatedAt = channel.CreatedAt,
            UpdatedAt = channel.UpdatedAt
        };
    }

    public async Task<ChannelDto?> CreateChannelAsync(int serverId, CreateChannelDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            return null;
        }

        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.ServerCategories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.ServerId == serverId);

            if (!categoryExists)
            {
                return null;
            }
        }

        var channel = new Channel
        {
            ServerId = serverId,
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Channels.Add(channel);
        await _context.SaveChangesAsync();

        return new ChannelDto
        {
            Id = channel.Id,
            ServerId = channel.ServerId,
            CategoryId = channel.CategoryId,
            Name = channel.Name,
            CreatedAt = channel.CreatedAt,
            UpdatedAt = channel.UpdatedAt
        };
    }

    public async Task<ChannelDto?> UpdateChannelAsync(int serverId, int channelId, UpdateChannelDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            return null;
        }

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            return null;
        }

        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.ServerCategories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.ServerId == serverId);

            if (!categoryExists)
            {
                return null;
            }
        }

        channel.Name = dto.Name;
        channel.CategoryId = dto.CategoryId;
        channel.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ChannelDto
        {
            Id = channel.Id,
            ServerId = channel.ServerId,
            CategoryId = channel.CategoryId,
            Name = channel.Name,
            CreatedAt = channel.CreatedAt,
            UpdatedAt = channel.UpdatedAt
        };
    }

    public async Task<bool> DeleteChannelAsync(int serverId, int channelId, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            return false;
        }

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            return false;
        }

        _context.Channels.Remove(channel);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ChatDto>> GetChatsForChannelAsync(int serverId, int channelId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return Enumerable.Empty<ChatDto>();
        }

        var channelExists = await _context.Channels
            .AnyAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (!channelExists)
        {
            return Enumerable.Empty<ChatDto>();
        }

        return await _context.Chats
            .Where(ch => ch.ChannelId == channelId)
            .Include(ch => ch.Sender)
            .OrderBy(ch => ch.CreatedAt)
            .Select(ch => new ChatDto
            {
                Id = ch.Id,
                ChannelId = ch.ChannelId,
                SenderId = ch.SenderId,
                SenderUsername = ch.Sender.Username,
                Content = ch.Content,
                HasBeenEdited = ch.HasBeenEdited,
                CreatedAt = ch.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<ChatDto?> GetChatByIdAsync(int serverId, int channelId, int chatId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return null;
        }

        var chat = await _context.Chats
            .Include(ch => ch.Channel)
            .Include(ch => ch.Sender)
            .FirstOrDefaultAsync(ch =>
                ch.Id == chatId &&
                ch.ChannelId == channelId &&
                ch.Channel.ServerId == serverId);

        if (chat is null)
        {
            return null;
        }

        return new ChatDto
        {
            Id = chat.Id,
            ChannelId = chat.ChannelId,
            SenderId = chat.SenderId,
            SenderUsername = chat.Sender.Username,
            Content = chat.Content,
            HasBeenEdited = chat.HasBeenEdited,
            CreatedAt = chat.CreatedAt
        };
    }

    public async Task<ChatDto?> CreateChatAsync(int serverId, int channelId, CreateChatDto dto, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return null;
        }

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel is null)
        {
            return null;
        }

        var chat = new Chat
        {
            ChannelId = channelId,
            SenderId = userId,
            Content = dto.Content,
            HasBeenEdited = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();

        return new ChatDto
        {
            Id = chat.Id,
            ChannelId = chat.ChannelId,
            SenderId = chat.SenderId,
            SenderUsername = (await _context.Users
                .Where(u => u.Id == chat.SenderId)
                .Select(u => u.Username)
                .FirstAsync()),
            Content = chat.Content,
            HasBeenEdited = chat.HasBeenEdited,
            CreatedAt = chat.CreatedAt
        };
    }

    public async Task<ChatDto?> UpdateChatAsync(int serverId, int channelId, int chatId, UpdateChatDto dto, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return null;
        }

        var chat = await _context.Chats
            .Include(ch => ch.Channel)
            .Include(ch => ch.Sender)
            .FirstOrDefaultAsync(ch =>
                ch.Id == chatId &&
                ch.ChannelId == channelId &&
                ch.Channel.ServerId == serverId &&
                ch.SenderId == userId);

        if (chat is null)
        {
            return null;
        }

        chat.Content = dto.Content;
        chat.HasBeenEdited = true;
        await _context.SaveChangesAsync();

        return new ChatDto
        {
            Id = chat.Id,
            ChannelId = chat.ChannelId,
            SenderId = chat.SenderId,
            SenderUsername = chat.Sender.Username,
            Content = chat.Content,
            HasBeenEdited = chat.HasBeenEdited,
            CreatedAt = chat.CreatedAt
        };
    }

    public async Task<bool> DeleteChatAsync(int serverId, int channelId, int chatId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return false;
        }

        var chat = await _context.Chats
            .Include(ch => ch.Channel)
            .FirstOrDefaultAsync(ch =>
                ch.Id == chatId &&
                ch.ChannelId == channelId &&
                ch.Channel.ServerId == serverId &&
                ch.SenderId == userId);

        if (chat is null)
        {
            return false;
        }

        _context.Chats.Remove(chat);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<UserDto>> GetUsersForServerAsync(int serverId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            return Enumerable.Empty<UserDto>();
        }

        return await _context.ServerUsers
            .Where(su => su.ServerId == serverId)
            .Include(su => su.User)
            .OrderBy(su => su.User.Username)
            .Select(su => new UserDto
            {
                Id = su.User.Id,
                Username = su.User.Username,
                Email = su.User.Email,
                CreatedAt = su.User.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<bool> AddUserToServerAsync(int serverId, int targetUserId, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            return false;
        }

        var userExists = await _context.Users.AnyAsync(u => u.Id == targetUserId);
        if (!userExists)
        {
            return false;
        }

        var alreadyMember = await _context.ServerUsers
            .AnyAsync(su => su.ServerId == serverId && su.UserId == targetUserId);
        if (alreadyMember)
        {
            return true;
        }

        _context.ServerUsers.Add(new ServerUser
        {
            ServerId = serverId,
            UserId = targetUserId,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return true;
    }
}

