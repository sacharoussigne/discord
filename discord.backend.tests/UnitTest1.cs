using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace discord.backend.tests;

public class AuthEndpointsTests(DiscordWebApplicationFactory factory) : IClassFixture<DiscordWebApplicationFactory>
{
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
    }

    [Fact]
    public async Task Register_CreateServer_ThenListServers_WritesToDatabase()
    {
        using var client = factory.CreateClient();

        var registerPayload = JsonSerializer.Serialize(new
        {
            username = "test_user",
            email = "test_user@example.com",
            password = "password123"
        });

        using var registerResponse = await client.PostAsync(
            "/api/auth/register",
            new StringContent(registerPayload, Encoding.UTF8, "application/json"));

        registerResponse.EnsureSuccessStatusCode();

        var registerBody = await registerResponse.Content.ReadAsStringAsync();
        var auth = JsonSerializer.Deserialize<TokenResponse>(registerBody, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.AccessToken));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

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

    private sealed class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
    }
}
