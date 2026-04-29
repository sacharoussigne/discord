using Discord.Models.DTOs;

namespace Discord.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
}

