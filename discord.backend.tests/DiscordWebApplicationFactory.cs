using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace discord.backend.tests;

public sealed class DiscordWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "Server=127.0.0.1;Port=3306;Database=discord;User=root;Password=ignored;");
        Environment.SetEnvironmentVariable("Database__ServerVersion", "8.0.36-mysql");
        Environment.SetEnvironmentVariable("JwtSettings__SecretKey", "CHANGE_ME_MIN_32_CHARS_FOR_TESTS_ONLY____");
        Environment.SetEnvironmentVariable("JwtSettings__Issuer", "Discord");
        Environment.SetEnvironmentVariable("JwtSettings__Audience", "Discord");
        Environment.SetEnvironmentVariable("JwtSettings__ExpiryMinutes", "60");

        builder.UseEnvironment("Development");
    }
}

