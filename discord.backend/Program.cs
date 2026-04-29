using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Discord.Data;
using Discord.Extensions;
using Discord.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddDiscordDb(builder.Configuration)
    .AddDiscordCors(builder.Configuration)
    .AddDiscordAuth(builder.Configuration)
    .AddDiscordSwagger()
    .AddDiscordServices();

builder.Services.AddProblemDetails();

builder.Services.AddControllers()
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.WriteIndented = builder.Environment.IsDevelopment();
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

// Configure lowercase routes
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = true;
});

var app = builder.Build();
var isDevelopment = app.Environment.IsDevelopment();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "DISCORD API v1");
        options.RoutePrefix = string.Empty; // Swagger UI at the root
        options.DisplayRequestDuration();
        options.EnableTryItOutByDefault();
    });
}

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (exceptionHandlerFeature?.Error is null)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            return;
        }

        var (statusCode, title) = exceptionHandlerFeature.Error switch
        {
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title
        };

        problemDetails.Extensions["traceId"] = context.TraceIdentifier;
        if (isDevelopment)
        {
            problemDetails.Extensions["errorType"] = exceptionHandlerFeature.Error.GetType().FullName;
            problemDetails.Extensions["errorMessage"] = exceptionHandlerFeature.Error.Message;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problemDetails);
    });
});

app.UseHttpsRedirection();

// CORS before auth
app.UseCors("FrontendCors");

// Authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }