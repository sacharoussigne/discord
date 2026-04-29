using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace discord.backend.tests;

public class AuthEndpointsTests(DiscordWebApplicationFactory factory) : IClassFixture<DiscordWebApplicationFactory>
{
    private const string Password = "password123";

    [Fact]
    public async Task ValidateToken_WithoutJwt_ReturnsUnauthorized()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/api/auth/validate");
        if (response.StatusCode != HttpStatusCode.Unauthorized)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new Xunit.Sdk.XunitException(
                $"Expected 401 Unauthorized but got {(int)response.StatusCode} {response.StatusCode}. Body: {body}");
        }

        var bodyUnauthorized = await response.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(bodyUnauthorized, JsonOptions);
        Assert.Equal("UNAUTHORIZED", problem?.Code);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorizedProblemDetailsCode()
    {
        using var client = factory.CreateClient();

        var payload = JsonSerializer.Serialize(new { emailOrUsername = "nope", password = "nope" });
        using var response = await client.PostAsync(
            "/api/auth/login",
            new StringContent(payload, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(body, JsonOptions);
        Assert.Equal("AUTH_INVALID_CREDENTIALS", problem?.Code);
    }

    [Fact]
    public async Task Register_CreateServer_ThenListServers_WritesToDatabase()
    {
        using var client = factory.CreateClient();

        var token = await RegisterAndGetAccessToken(client, "test_user", "test_user@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createServerPayload = JsonSerializer.Serialize(new { name = "My test server" });
        using var createServerResponse = await client.PostAsync(
            "/api/servers",
            new StringContent(createServerPayload, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Created, createServerResponse.StatusCode);

        using var listServersResponse = await client.GetAsync("/api/servers");
        listServersResponse.EnsureSuccessStatusCode();

        var listBody = await listServersResponse.Content.ReadAsStringAsync();
        Assert.Contains("My test server", listBody);
    }

    [Fact]
    public async Task GetServer_UnknownId_ReturnsNotFound()
    {
        using var client = factory.CreateClient();

        var token = await RegisterAndGetAccessToken(client, "u404", "u404@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/servers/999999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(body, JsonOptions);
        Assert.Equal("SERVER_NOT_FOUND", problem?.Code);
    }

    [Fact]
    public async Task UpdateServer_ByNonOwner_ReturnsForbidden()
    {
        using var ownerClient = factory.CreateClient();
        var ownerToken = await RegisterAndGetAccessToken(ownerClient, "owner", "owner@example.com");
        ownerClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ownerToken);

        using var createServerResponse = await ownerClient.PostAsync(
            "/api/servers",
            new StringContent(JsonSerializer.Serialize(new { name = "Owned server" }), Encoding.UTF8, "application/json"));

        createServerResponse.EnsureSuccessStatusCode();

        var createBody = await createServerResponse.Content.ReadAsStringAsync();
        var createdServer = JsonSerializer.Deserialize<ServerResponse>(createBody, JsonOptions);
        Assert.NotNull(createdServer);

        using var otherClient = factory.CreateClient();
        var otherToken = await RegisterAndGetAccessToken(otherClient, "other", "other@example.com");
        otherClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", otherToken);

        using var updateResponse = await otherClient.PutAsync(
            $"/api/servers/{createdServer!.Id}",
            new StringContent(JsonSerializer.Serialize(new { name = "Hacked" }), Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Forbidden, updateResponse.StatusCode);

        var body = await updateResponse.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(body, JsonOptions);
        Assert.Equal("SERVER_NOT_OWNER", problem?.Code);
    }

    [Fact]
    public async Task JwtForbidden_WhenMissingRequiredClaim_ReturnsProblemDetailsCode()
    {
        using var client = factory.CreateClient();

        var token = await RegisterAndGetAccessToken(client, "not_admin", "not_admin@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/diagnostics/admin");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        var problem = JsonSerializer.Deserialize<ProblemDetailsResponse>(body, JsonOptions);
        Assert.Equal("FORBIDDEN", problem?.Code);
    }

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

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

    private sealed class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
    }

    private sealed class ServerResponse
    {
        public int Id { get; set; }
    }

    private sealed class ProblemDetailsResponse
    {
        public string? Title { get; set; }
        public int? Status { get; set; }
        public string? Detail { get; set; }
        public string? Code { get; set; }
        public string? TraceId { get; set; }
    }
}
