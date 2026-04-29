using Discord.Models.DTOs;
using Discord.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Discord.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ServersController : ControllerBase
{
    private readonly IServerService _serverService;
    private readonly ILogger<ServersController> _logger;
    private readonly ICurrentUserService _currentUserService;

    public ServersController(
        IServerService serverService,
        ILogger<ServersController> logger,
        ICurrentUserService currentUserService)
    {
        _serverService = serverService;
        _logger = logger;
        _currentUserService = currentUserService;
    }

    private int GetCurrentUserId()
    {
        var userId = _currentUserService.UserId;
        if (userId is null)
        {
            throw new UnauthorizedAccessException("Utilisateur non authentifié");
        }

        return userId.Value;
    }

    /// <summary>
    /// Gets the list of servers the current user belongs to.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ServerDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ServerDto>>> GetServers()
    {
        var userId = GetCurrentUserId();
        var servers = await _serverService.GetServersForUserAsync(userId);
        return Ok(servers);
    }

    /// <summary>
    /// Gets a server by its identifier (must be owned by the current user).
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ServerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServerDto>> GetServer(int id)
    {
        var userId = GetCurrentUserId();
        var server = await _serverService.GetServerByIdAsync(id, userId);

        if (server == null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Server not found.");
        }

        return Ok(server);
    }

    /// <summary>
    /// Creates a new server.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ServerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServerDto>> CreateServer([FromBody] CreateServerDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var server = await _serverService.CreateServerAsync(dto, userId);

        return CreatedAtAction(nameof(GetServer), new { id = server.Id }, server);
    }

    /// <summary>
    /// Updates an existing server.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ServerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServerDto>> UpdateServer(int id, [FromBody] UpdateServerDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var server = await _serverService.UpdateServerAsync(id, dto, userId);

        if (server == null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Server not found.");
        }

        return Ok(server);
    }

    /// <summary>
    /// Deletes a server owned by the current user.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteServer(int id)
    {
        var userId = GetCurrentUserId();
        var result = await _serverService.DeleteServerAsync(id, userId);

        if (!result)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Server not found.");
        }

        return NoContent();
    }

    [HttpGet("{serverId:int}/categories")]
    [ProducesResponseType(typeof(IEnumerable<ServerCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ServerCategoryDto>>> GetCategories(int serverId)
    {
        var userId = GetCurrentUserId();
        var categories = await _serverService.GetCategoriesForServerAsync(serverId, userId);
        return Ok(categories);
    }

    [HttpGet("{serverId:int}/categories/{categoryId:int}")]
    [ProducesResponseType(typeof(ServerCategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServerCategoryDto>> GetCategory(int serverId, int categoryId)
    {
        var userId = GetCurrentUserId();
        var category = await _serverService.GetCategoryByIdAsync(serverId, categoryId, userId);

        if (category == null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Category not found.");
        }

        return Ok(category);
    }

    [HttpPost("{serverId:int}/categories")]
    [ProducesResponseType(typeof(ServerCategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServerCategoryDto>> CreateCategory(int serverId, [FromBody] CreateServerCategoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var category = await _serverService.CreateCategoryAsync(serverId, dto, userId);

        if (category == null)
        {
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Forbidden.");
        }

        return CreatedAtAction(nameof(GetCategory), new { serverId, categoryId = category.Id }, category);
    }

    [HttpPut("{serverId:int}/categories/{categoryId:int}")]
    [ProducesResponseType(typeof(ServerCategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServerCategoryDto>> UpdateCategory(int serverId, int categoryId, [FromBody] UpdateServerCategoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var category = await _serverService.UpdateCategoryAsync(serverId, categoryId, dto, userId);

        if (category == null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Category not found, or access denied.");
        }

        return Ok(category);
    }

    [HttpDelete("{serverId:int}/categories/{categoryId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteCategory(int serverId, int categoryId)
    {
        var userId = GetCurrentUserId();
        var result = await _serverService.DeleteCategoryAsync(serverId, categoryId, userId);

        if (!result)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Category not found, or access denied.");
        }

        return NoContent();
    }

    [HttpGet("{serverId:int}/channels")]
    [ProducesResponseType(typeof(IEnumerable<ChannelDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ChannelDto>>> GetChannels(int serverId)
    {
        var userId = GetCurrentUserId();
        var channels = await _serverService.GetChannelsForServerAsync(serverId, userId);
        return Ok(channels);
    }

    [HttpGet("{serverId:int}/channels/{channelId:int}")]
    [ProducesResponseType(typeof(ChannelDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ChannelDto>> GetChannel(int serverId, int channelId)
    {
        var userId = GetCurrentUserId();
        var channel = await _serverService.GetChannelByIdAsync(serverId, channelId, userId);

        if (channel == null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Channel not found.");
        }

        return Ok(channel);
    }

    [HttpPost("{serverId:int}/channels")]
    [ProducesResponseType(typeof(ChannelDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChannelDto>> CreateChannel(int serverId, [FromBody] CreateChannelDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var channel = await _serverService.CreateChannelAsync(serverId, dto, userId);

        if (channel == null)
        {
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Forbidden.");
        }

        return CreatedAtAction(nameof(GetChannel), new { serverId, channelId = channel.Id }, channel);
    }

    [HttpPut("{serverId:int}/channels/{channelId:int}")]
    [ProducesResponseType(typeof(ChannelDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ChannelDto>> UpdateChannel(int serverId, int channelId, [FromBody] UpdateChannelDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var channel = await _serverService.UpdateChannelAsync(serverId, channelId, dto, userId);

        if (channel == null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Channel not found, or access denied.");
        }

        return Ok(channel);
    }

    [HttpDelete("{serverId:int}/channels/{channelId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteChannel(int serverId, int channelId)
    {
        var userId = GetCurrentUserId();
        var result = await _serverService.DeleteChannelAsync(serverId, channelId, userId);

        if (!result)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Channel not found, or access denied.");
        }

        return NoContent();
    }

    [HttpGet("{serverId:int}/users")]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetUsersForServer(int serverId)
    {
        var userId = GetCurrentUserId();
        var users = await _serverService.GetUsersForServerAsync(serverId, userId);

        if (!users.Any())
        {
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Forbidden.");
        }

        return Ok(users);
    }

    [HttpPost("{serverId:int}/users/{targetUserId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> AddUserToServer(int serverId, int targetUserId)
    {
        var userId = GetCurrentUserId();
        var result = await _serverService.AddUserToServerAsync(serverId, targetUserId, userId);

        if (!result)
        {
            // Either the user was not found, or the current user is not the owner
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Forbidden.");
        }

        return NoContent();
    }

    [HttpGet("{serverId:int}/channels/{channelId:int}/chats")]
    [ProducesResponseType(typeof(IEnumerable<ChatDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ChatDto>>> GetChats(int serverId, int channelId)
    {
        var userId = GetCurrentUserId();
        var chats = await _serverService.GetChatsForChannelAsync(serverId, channelId, userId);
        return Ok(chats);
    }

    [HttpGet("{serverId:int}/channels/{channelId:int}/chats/{chatId:int}")]
    [ProducesResponseType(typeof(ChatDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ChatDto>> GetChat(int serverId, int channelId, int chatId)
    {
        var userId = GetCurrentUserId();
        var chat = await _serverService.GetChatByIdAsync(serverId, channelId, chatId, userId);

        if (chat is null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Message not found.");
        }

        return Ok(chat);
    }

    [HttpPost("{serverId:int}/channels/{channelId:int}/chats")]
    [ProducesResponseType(typeof(ChatDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChatDto>> CreateChat(int serverId, int channelId, [FromBody] CreateChatDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var chat = await _serverService.CreateChatAsync(serverId, channelId, dto, userId);

        if (chat is null)
        {
            return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Forbidden.");
        }

        return CreatedAtAction(nameof(GetChat), new { serverId, channelId, chatId = chat.Id }, chat);
    }

    [HttpPut("{serverId:int}/channels/{channelId:int}/chats/{chatId:int}")]
    [ProducesResponseType(typeof(ChatDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ChatDto>> UpdateChat(int serverId, int channelId, int chatId, [FromBody] UpdateChatDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = GetCurrentUserId();
        var chat = await _serverService.UpdateChatAsync(serverId, channelId, chatId, dto, userId);

        if (chat is null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Message not found, or access denied.");
        }

        return Ok(chat);
    }

    [HttpDelete("{serverId:int}/channels/{channelId:int}/chats/{chatId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteChat(int serverId, int channelId, int chatId)
    {
        var userId = GetCurrentUserId();
        var result = await _serverService.DeleteChatAsync(serverId, channelId, chatId, userId);

        if (!result)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not found.", detail: "Message not found, or access denied.");
        }

        return NoContent();
    }
}

