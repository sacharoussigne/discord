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
    private const long MaxServerImageBytes = 1_048_576;
    private static readonly HashSet<string> AllowedServerImageContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png",
        "image/jpeg",
        "image/webp",
        "image/gif"
    };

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

    private static ApiException ForbiddenNotOwner() =>
        new(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotOwner);

    private static ApiException ForbiddenNotMember() =>
        new(StatusCodes.Status403Forbidden, "Forbidden.", ErrorCodes.Servers.NotMember);

    private static ApiException NotFoundServer() =>
        new(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ServerNotFound, "Server not found.");

    private static ApiException NotFoundCategory() =>
        new(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.CategoryNotFound, "Category not found.");

    private static ApiException NotFoundChannel() =>
        new(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.ChannelNotFound, "Channel not found.");

    private static ApiException NotFoundMessage() =>
        new(StatusCodes.Status404NotFound, "Not found.", ErrorCodes.Servers.MessageNotFound, "Message not found.");

    private async Task EnsureMemberAsync(int serverId, int userId)
    {
        if (!await IsUserMemberOfServerAsync(serverId, userId))
        {
            throw ForbiddenNotMember();
        }
    }

    private async Task EnsureOwnerAsync(int serverId, int userId)
    {
        if (!await IsUserOwnerOfServerAsync(serverId, userId))
        {
            throw ForbiddenNotOwner();
        }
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
        var result = await _context.Servers
            .AsNoTracking()
            .Where(s => s.Id == serverId)
            .Select(s => new
            {
                s.OwnerId,
                Dto = new ServerDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Image = s.Image,
                    OwnerId = s.OwnerId,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                }
            })
            .FirstOrDefaultAsync();

        if (result is null) throw NotFoundServer();
        if (result.OwnerId != userId) throw ForbiddenNotOwner();

        return result.Dto;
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
            throw NotFoundServer();
        }

        if (server.OwnerId != userId) throw ForbiddenNotOwner();

        server.Name = dto.Name;
        server.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await _context.Servers
            .AsNoTracking()
            .Where(s => s.Id == server.Id)
            .Select(DtoMappings.ServerToDto)
            .FirstAsync();
    }

    public async Task<ServerDto> UploadServerImageAsync(int serverId, IFormFile file, int userId)
    {
        var server = await _context.Servers.FirstOrDefaultAsync(s => s.Id == serverId);
        if (server is null)
        {
            throw NotFoundServer();
        }

        if (server.OwnerId != userId) throw ForbiddenNotOwner();

        if (file is null || file.Length <= 0)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Bad request.",
                ErrorCodes.Servers.InvalidImage,
                "File is required.");
        }

        if (file.Length > MaxServerImageBytes)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Bad request.",
                ErrorCodes.Servers.ImageTooLarge,
                $"Image must be <= {MaxServerImageBytes} bytes.");
        }

        if (string.IsNullOrWhiteSpace(file.ContentType) || !AllowedServerImageContentTypes.Contains(file.ContentType))
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Bad request.",
                ErrorCodes.Servers.InvalidImage,
                "Unsupported image type.");
        }

        await using var ms = new MemoryStream(capacity: (int)file.Length);
        await file.CopyToAsync(ms);
        var base64 = Convert.ToBase64String(ms.ToArray());

        server.Image = $"data:{file.ContentType};base64,{base64}";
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
            throw NotFoundServer();
        }

        if (server.OwnerId != userId) throw ForbiddenNotOwner();

        // Delete ServerUser links first, then delete the server
        _context.ServerUsers.RemoveRange(server.ServerUsers);
        _context.Servers.Remove(server);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ServerCategoryDto>> GetCategoriesForServerAsync(int serverId, int userId)
    {
        await EnsureMemberAsync(serverId, userId);

        return await _context.ServerCategories
            .AsNoTracking()
            .Where(c => c.ServerId == serverId)
            .OrderBy(c => c.Name)
            .Select(DtoMappings.ServerCategoryToDto)
            .ToListAsync();
    }

    public async Task<ServerCategoryDto> GetCategoryByIdAsync(int serverId, int categoryId, int userId)
    {
        await EnsureMemberAsync(serverId, userId);

        var category = await _context.ServerCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            throw NotFoundCategory();
        }

        return await _context.ServerCategories
            .AsNoTracking()
            .Where(c => c.Id == category.Id)
            .Select(DtoMappings.ServerCategoryToDto)
            .FirstAsync();
    }

    public async Task<ServerCategoryDto> CreateCategoryAsync(int serverId, CreateServerCategoryDto dto, int userId)
    {
        await EnsureOwnerAsync(serverId, userId);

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
        await EnsureOwnerAsync(serverId, userId);

        var category = await _context.ServerCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            throw NotFoundCategory();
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
        await EnsureOwnerAsync(serverId, userId);

        var category = await _context.ServerCategories
            .FirstOrDefaultAsync(c => c.Id == categoryId && c.ServerId == serverId);

        if (category == null)
        {
            throw NotFoundCategory();
        }

        var channels = await _context.Channels
            .Where(ch => ch.ServerId == serverId && ch.CategoryId == categoryId)
            .ToListAsync();

        foreach (var channel in channels)
        {
            channel.CategoryId = null;
            channel.UpdatedAt = DateTime.UtcNow;
        }

        _context.ServerCategories.Remove(category);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<ChannelDto>> GetChannelsForServerAsync(int serverId, int userId)
    {
        await EnsureMemberAsync(serverId, userId);

        return await _context.Channels
            .AsNoTracking()
            .Where(ch => ch.ServerId == serverId)
            .OrderBy(ch => ch.Name)
            .Select(DtoMappings.ChannelToDto)
            .ToListAsync();
    }

    public async Task<ChannelDto> GetChannelByIdAsync(int serverId, int channelId, int userId)
    {
        await EnsureMemberAsync(serverId, userId);

        var channel = await _context.Channels
            .AsNoTracking()
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            throw NotFoundChannel();
        }

        return await _context.Channels
            .AsNoTracking()
            .Where(ch => ch.Id == channel.Id)
            .Select(DtoMappings.ChannelToDto)
            .FirstAsync();
    }

    public async Task<ChannelDto> CreateChannelAsync(int serverId, CreateChannelDto dto, int userId)
    {
        await EnsureOwnerAsync(serverId, userId);

        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.ServerCategories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.ServerId == serverId);

            if (!categoryExists)
            {
                throw NotFoundCategory();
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
        await EnsureOwnerAsync(serverId, userId);

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            throw NotFoundChannel();
        }

        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.ServerCategories
                .AnyAsync(c => c.Id == dto.CategoryId.Value && c.ServerId == serverId);

            if (!categoryExists)
            {
                throw NotFoundCategory();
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
        await EnsureOwnerAsync(serverId, userId);

        var channel = await _context.Channels
            .FirstOrDefaultAsync(ch => ch.Id == channelId && ch.ServerId == serverId);

        if (channel == null)
        {
            throw NotFoundChannel();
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

