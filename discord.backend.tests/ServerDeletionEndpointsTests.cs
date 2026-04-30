using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace discord.backend.tests;

public class ServerDeletionEndpointsTests(DiscordWebApplicationFactory factory) : IClassFixture<DiscordWebApplicationFactory>
{
    private const string Password = "password123";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task DeleteCategory_MovesChannelsToRoot()
    {
        using var client = factory.CreateClient();

        var token = await RegisterAndGetAccessToken(client, "delcat_owner", "delcat_owner@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var serverId = await CreateServer(client, "Deletion test server");
        var categoryId = await CreateCategory(client, serverId, "My category");
        var channelId = await CreateChannel(client, serverId, "my-channel", categoryId);

        using var deleteCategoryResponse = await client.DeleteAsync($"/api/servers/{serverId}/categories/{categoryId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteCategoryResponse.StatusCode);

        using var listChannelsResponse = await client.GetAsync($"/api/servers/{serverId}/channels");
        listChannelsResponse.EnsureSuccessStatusCode();

        var listBody = await listChannelsResponse.Content.ReadAsStringAsync();
        var channels = JsonSerializer.Deserialize<List<ChannelResponse>>(listBody, JsonOptions);
        Assert.NotNull(channels);

        var channel = channels!.Single(ch => ch.Id == channelId);
        Assert.Null(channel.CategoryId);
    }

    [Fact]
    public async Task DeleteChannel_ThenGet_ReturnsNotFoundProblemDetailsCode()
    {
        using var client = factory.CreateClient();

        var token = await RegisterAndGetAccessToken(client, "delch_owner", "delch_owner@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var serverId = await CreateServer(client, "Delete channel server");
        var channelId = await CreateChannel(client, serverId, "to-delete", categoryId: null);

        using var deleteResponse = await client.DeleteAsync($"/api/servers/{serverId}/channels/{channelId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var getResponse = await client.GetAsync($"/api/servers/{serverId}/channels/{channelId}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        var body = await getResponse.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(body, JsonOptions);
        Assert.Equal("CHANNEL_NOT_FOUND", problem?.Code);
    }

    private async Task<string> RegisterAndGetAccessToken(HttpClient client, string username, string email)
    {
        var registerPayload = JsonSerializer.Serialize(new { username, email, password = Password });
        using var response = await client.PostAsync(
            "/api/auth/register",
            new StringContent(registerPayload, Encoding.UTF8, "application/json"));

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        var auth = JsonSerializer.Deserialize<TokenResponse>(body, JsonOptions);
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.AccessToken));
        return auth.AccessToken;
    }

    private static async Task<int> CreateServer(HttpClient client, string name)
    {
        using var createResponse = await client.PostAsync(
            "/api/servers",
            new StringContent(JsonSerializer.Serialize(new { name }), Encoding.UTF8, "application/json"));

        createResponse.EnsureSuccessStatusCode();

        var body = await createResponse.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<ServerResponse>(body, JsonOptions);
        Assert.NotNull(created);
        return created!.Id;
    }

    private static async Task<int> CreateCategory(HttpClient client, int serverId, string name)
    {
        using var createResponse = await client.PostAsync(
            $"/api/servers/{serverId}/categories",
            new StringContent(JsonSerializer.Serialize(new { name }), Encoding.UTF8, "application/json"));

        createResponse.EnsureSuccessStatusCode();

        var body = await createResponse.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<CategoryResponse>(body, JsonOptions);
        Assert.NotNull(created);
        return created!.Id;
    }

    private static async Task<int> CreateChannel(HttpClient client, int serverId, string name, int? categoryId)
    {
        using var createResponse = await client.PostAsync(
            $"/api/servers/{serverId}/channels",
            new StringContent(JsonSerializer.Serialize(new { name, categoryId }), Encoding.UTF8, "application/json"));

        createResponse.EnsureSuccessStatusCode();

        var body = await createResponse.Content.ReadAsStringAsync();
        var created = JsonSerializer.Deserialize<ChannelResponse>(body, JsonOptions);
        Assert.NotNull(created);
        return created!.Id;
    }

    private sealed class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
    }

    private sealed class ServerResponse
    {
        public int Id { get; set; }
    }

    private sealed class CategoryResponse
    {
        public int Id { get; set; }
    }

    private sealed class ChannelResponse
    {
        public int Id { get; set; }
        public int? CategoryId { get; set; }
    }

    private sealed class ProblemDetailsResponse
    {
        public string? Code { get; set; }
    }
}

