using Discord.Data;
using Discord.Errors;
using Discord.Mapping;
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
            .AsNoTracking()
            .Where(s =>
                s.OwnerId == userId ||
                s.ServerUsers.Any(su => su.UserId == userId))
            .OrderBy(s => s.Name)
            .Select(DtoMappings.ServerToDto)
            .ToListAsync();
    }

    public async Task<ServerDto> GetServerByIdAsync(int serverId, int userId)
    {
        var server = await _context.Servers
            .AsNoTracking()
            .Where(s => s.Id == serverId && s.OwnerId == userId)
            .Select(DtoMappings.ServerToDto)
            .FirstOrDefaultAsync();

        if (server is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ServerNotFound, "Server not found.");
        }

        return server;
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

        // The owner is also a server member
        _context.ServerUsers.Add(new ServerUser
        {
            Server = server,
            UserId = ownerId,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return await _context.Servers
            .AsNoTracking()
            .Where(s => s.Id == server.Id)
            .Select(DtoMappings.ServerToDto)
            .FirstAsync();
    }

    public async Task<ServerDto> UpdateServerAsync(int serverId, UpdateServerDto dto, int userId)
    {
        var server = await _context.Servers.FirstOrDefaultAsync(s => s.Id == serverId);
        if (server is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ServerNotFound, "Server not found.");
        }

        if (server.OwnerId != userId)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        server.Name = dto.Name;
        server.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await _context.Servers
            .AsNoTracking()
            .Where(s => s.Id == server.Id)
            .Select(DtoMappings.ServerToDto)
            .FirstAsync();
    }

    public async Task<bool> DeleteServerAsync(int serverId, int userId)
    {
        var server = await _context.Servers
            .Include(s => s.ServerUsers)
            .FirstOrDefaultAsync(s => s.Id == serverId);

        if (server is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ServerNotFound, "Server not found.");
        }

        if (server.OwnerId != userId)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        // Delete ServerUser links first, then delete the server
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
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        return await _context.ServerCategories
            .AsNoTracking()
            .Where(c => c.ServerId == serverId)
            .OrderBy(c => c.Name)
            .Select(DtoMappings.ServerCategoryToDto)
            .ToListAsync();
    }

    public async Task<ServerCategoryDto> GetCategoryByIdAsync(int serverId, int categoryId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        var category = await _context.ServerCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.CategoryNotFound, "Category not found.");
        }

        return await _context.ServerCategories
            .AsNoTracking()
            .Where(c => c.Id == category.Id)
            .Select(DtoMappings.ServerCategoryToDto)
            .FirstAsync();
    }

    public async Task<ServerCategoryDto> CreateCategoryAsync(int serverId, CreateServerCategoryDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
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

        return await _context.ServerCategories
            .AsNoTracking()
            .Where(c => c.Id == category.Id)
            .Select(DtoMappings.ServerCategoryToDto)
            .FirstAsync();
    }

    public async Task<ServerCategoryDto> UpdateCategoryAsync(int serverId, int categoryId, UpdateServerCategoryDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        var category = await _context.ServerCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.CategoryNotFound, "Category not found.");
        }

        category.Name = dto.Name;
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await _context.ServerCategories
            .AsNoTracking()
            .Where(c => c.Id == category.Id)
            .Select(DtoMappings.ServerCategoryToDto)
            .FirstAsync();
    }

    public async Task<bool> DeleteCategoryAsync(int serverId, int categoryId, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        var category = await _context.ServerCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.CategoryNotFound, "Category not found.");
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
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        return await _context.Channels
            .AsNoTracking()
            .Where(ch => ch.ServerId == serverId)
            .OrderBy(ch => ch.Name)
            .Select(DtoMappings.ChannelToDto)
            .ToListAsync();
    }

    public async Task<ChannelDto> GetChannelByIdAsync(int serverId, int channelId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        var channel = await _context.Channels
            .AsNoTracking()
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ChannelNotFound, "Channel not found.");
        }

        return await _context.Channels
            .AsNoTracking()
            .Where(ch => ch.Id == channel.Id)
            .Select(DtoMappings.ChannelToDto)
            .FirstAsync();
    }

    public async Task<ChannelDto> CreateChannelAsync(int serverId, CreateChannelDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.ServerCategories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.ServerId == serverId);

            if (!categoryExists)
            {
                throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.CategoryNotFound, "Category not found.");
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

        return await _context.Channels
            .AsNoTracking()
            .Where(ch => ch.Id == channel.Id)
            .Select(DtoMappings.ChannelToDto)
            .FirstAsync();
    }

    public async Task<ChannelDto> UpdateChannelAsync(int serverId, int channelId, UpdateChannelDto dto, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ChannelNotFound, "Channel not found.");
        }

        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.ServerCategories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.ServerId == serverId);

            if (!categoryExists)
            {
                throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.CategoryNotFound, "Category not found.");
            }
        }

        channel.Name = dto.Name;
        channel.CategoryId = dto.CategoryId;
        channel.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await _context.Channels
            .AsNoTracking()
            .Where(ch => ch.Id == channel.Id)
            .Select(DtoMappings.ChannelToDto)
            .FirstAsync();
    }

    public async Task<bool> DeleteChannelAsync(int serverId, int channelId, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ChannelNotFound, "Channel not found.");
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
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        var channelExists = await _context.Channels
            .AnyAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (!channelExists)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ChannelNotFound, "Channel not found.");
        }

        return await _context.Chats
            .AsNoTracking()
            .Where(ch => ch.ChannelId == channelId)
            .OrderBy(ch => ch.CreatedAt)
            .Select(DtoMappings.ChatToDto)
            .ToListAsync();
    }

    public async Task<ChatDto> GetChatByIdAsync(int serverId, int channelId, int chatId, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        var chat = await _context.Chats
            .AsNoTracking()
            .Include(ch => ch.Channel)
            .Include(ch => ch.Sender)
            .FirstOrDefaultAsync(ch =>
                ch.Id == chatId &&
                ch.ChannelId == channelId &&
                ch.Channel.ServerId == serverId);

        if (chat is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.MessageNotFound, "Message not found.");
        }

        return await _context.Chats
            .AsNoTracking()
            .Where(ch => ch.Id == chat.Id)
            .Select(DtoMappings.ChatToDto)
            .FirstAsync();
    }

    public async Task<ChatDto> CreateChatAsync(int serverId, int channelId, CreateChatDto dto, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        var senderUsername = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => u.Username)
            .FirstOrDefaultAsync() ?? string.Empty;

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ChannelNotFound, "Channel not found.");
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
            SenderUsername = senderUsername,
            Content = chat.Content,
            HasBeenEdited = chat.HasBeenEdited,
            CreatedAt = chat.CreatedAt
        };
    }

    public async Task<ChatDto> UpdateChatAsync(int serverId, int channelId, int chatId, UpdateChatDto dto, int userId)
    {
        var isMember = await IsUserMemberOfServerAsync(serverId, userId);
        if (!isMember)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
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
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.MessageNotFound, "Message not found.");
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
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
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
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.MessageNotFound, "Message not found.");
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
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);
        }

        return await _context.ServerUsers
            .AsNoTracking()
            .Where(su => su.ServerId == serverId)
            .OrderBy(su => su.User.Username)
            .Select(su => su.User)
            .Select(DtoMappings.UserToDto)
            .ToListAsync();
    }

    public async Task<bool> AddUserToServerAsync(int serverId, int targetUserId, int userId)
    {
        var isOwner = await IsUserOwnerOfServerAsync(serverId, userId);
        if (!isOwner)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);
        }

        var userExists = await _context.Users.AnyAsync(u => u.Id == targetUserId);
        if (!userExists)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.UserNotFound, "User not found.");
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

