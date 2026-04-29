using Discord.Data;
using Discord.Mapping;
using Discord.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Discord.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        return await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.Username)
            .Select(DtoMappings.UserToDto)
            .ToListAsync();
    }
}

