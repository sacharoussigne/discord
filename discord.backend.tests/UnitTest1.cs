using System.Net;

namespace discord.backend.tests;

public class AuthEndpointsTests(DiscordWebApplicationFactory factory) : IClassFixture<DiscordWebApplicationFactory>
{
    [Fact]
    public async Task SwaggerJson_InDevelopment_ReturnsOk()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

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
}
