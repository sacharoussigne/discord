using Discord.Models.DTOs;

namespace Discord.Services;

public interface IServerService
{
    Task<IEnumerable<ServerDto>> GetServersForUserAsync(int userId);
    Task<ServerDto> GetServerByIdAsync(int serverId, int userId);
    Task<ServerDto> CreateServerAsync(CreateServerDto dto, int ownerId);
    Task<ServerDto> UpdateServerAsync(int serverId, UpdateServerDto dto, int userId);
    Task<ServerDto> UploadServerImageAsync(int serverId, IFormFile file, int userId);
    Task<bool> DeleteServerAsync(int serverId, int userId);
    Task<IEnumerable<ServerCategoryDto>> GetCategoriesForServerAsync(int serverId, int userId);
    Task<ServerCategoryDto> GetCategoryByIdAsync(int serverId, int categoryId, int userId);
    Task<ServerCategoryDto> CreateCategoryAsync(int serverId, CreateServerCategoryDto dto, int userId);
    Task<ServerCategoryDto> UpdateCategoryAsync(int serverId, int categoryId, UpdateServerCategoryDto dto, int userId);
    Task<bool> DeleteCategoryAsync(int serverId, int categoryId, int userId);
    Task<IEnumerable<ChannelDto>> GetChannelsForServerAsync(int serverId, int userId);
    Task<ChannelDto> GetChannelByIdAsync(int serverId, int channelId, int userId);
    Task<ChannelDto> CreateChannelAsync(int serverId, CreateChannelDto dto, int userId);
    Task<ChannelDto> UpdateChannelAsync(int serverId, int channelId, UpdateChannelDto dto, int userId);
    Task<bool> DeleteChannelAsync(int serverId, int channelId, int userId);
    Task<IEnumerable<ChatDto>> GetChatsForChannelAsync(int serverId, int channelId, int userId);
    Task<ChatDto> GetChatByIdAsync(int serverId, int channelId, int chatId, int userId);
    Task<ChatDto> CreateChatAsync(int serverId, int channelId, CreateChatDto dto, int userId);
    Task<ChatDto> UpdateChatAsync(int serverId, int channelId, int chatId, UpdateChatDto dto, int userId);
    Task<bool> DeleteChatAsync(int serverId, int channelId, int chatId, int userId);
    Task<IEnumerable<UserDto>> GetUsersForServerAsync(int serverId, int userId);
    Task<bool> AddUserToServerAsync(int serverId, int targetUserId, int userId);
}

