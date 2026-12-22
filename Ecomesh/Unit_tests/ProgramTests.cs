using System.Net;
using System.Net.Http.Json;
using Ecomesh.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace Ecomesh.Unit_tests;

public class ProgramTests
{
    [Fact]
    public async Task PostTelemetry_WhenRateLimitAllows_ReturnsAcceptedAndCorrelationId()
    {
        await using var app = CreateApp(rateLimitAllows: true);
        await app.StartAsync();
        using var client = app.GetTestClient();
        client.BaseAddress = new Uri("https://localhost");

        using var response = await client.PostAsJsonAsync(
            "/api/telemetry",
            new { id = "sensor-1", timestamp = DateTime.UtcNow });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.True(response.Headers.Contains("X-Correlation-Id"));
    }

    [Fact]
    public async Task PostTelemetry_WhenRateLimitRejects_ReturnsTooManyRequests()
    {
        await using var app = CreateApp(rateLimitAllows: false);
        await app.StartAsync();
        using var client = app.GetTestClient();
        client.BaseAddress = new Uri("https://localhost");

        using var response = await client.PostAsJsonAsync(
            "/api/telemetry",
            new { id = "sensor-1", timestamp = DateTime.UtcNow });

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal(
            "Too many requests. Please slow down.",
            await response.Content.ReadAsStringAsync());
    }

    private static WebApplication CreateApp(bool rateLimitAllows)
    {
        return Program.CreateApp(
            ["--ConnectionStrings:Redis=localhost:6379"],
            builder =>
            {
                builder.WebHost.UseTestServer();
                builder.Services.RemoveAll<IRateLimiter>();
                builder.Services.AddSingleton<IRateLimiter>(new FixedRateLimiter(rateLimitAllows));
            });
    }

    private sealed class FixedRateLimiter(bool allows) : IRateLimiter
    {
        public Task<bool> Canopen(string telemid, int capacity, double refillRatePerSecond) =>
            Task.FromResult(allows);
    }
}
