using Ecomesh.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Moq;
using StackExchange.Redis;
using Xunit;

namespace Ecomesh.Unit_tests;

public class CorrelationIdMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_PreservesIncomingIdAndAddsResponseHeader()
    {
        await using var app = CreateCorrelationIdApp();
        await app.StartAsync();
        using var client = app.GetTestClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        request.Headers.Add("X-Correlation-Id", "request-id-123");

        using var response = await client.SendAsync(request);

        Assert.Equal("request-id-123", response.Headers.GetValues("X-Correlation-Id").Single());
    }

    [Fact]
    public async Task InvokeAsync_GeneratesIdWhenMissingAndAddsResponseHeader()
    {
        await using var app = CreateCorrelationIdApp();
        await app.StartAsync();
        using var client = app.GetTestClient();

        using var response = await client.GetAsync("/");

        var requestId = response.Headers.GetValues("X-Correlation-Id").Single();
        Assert.True(Guid.TryParse(requestId, out _));
    }

    private static WebApplication CreateCorrelationIdApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        var app = builder.Build();
        app.UseMiddleware<CorrelationIdmanager>();
        app.Run(_ => Task.CompletedTask);
        return app;
    }
}

public class RateLimiterTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    public async Task Canopen_ConvertsRedisResultToAllowedStatus(int redisResult, bool expected)
    {
        var database = new Mock<IDatabase>();
        var multiplexer = new Mock<IConnectionMultiplexer>();
        multiplexer
            .Setup(redis => redis.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
            .Returns(database.Object);
        database
            .Setup(redis => redis.ScriptEvaluateAsync(
                It.IsAny<string>(),
                It.IsAny<RedisKey[]>(),
                It.IsAny<RedisValue[]>(),
                It.IsAny<CommandFlags>()))
            .ReturnsAsync(RedisResult.Create(redisResult, ResultType.Integer));

        var limiter = new RateLimiter(multiplexer.Object);

        var result = await limiter.Canopen("node-7", capacity: 5, refillRatePerSecond: 2.5);

        Assert.Equal(expected, result);
        database.Verify(redis => redis.ScriptEvaluateAsync(
            It.IsAny<string>(),
            It.Is<RedisKey[]>(keys => keys.Length == 1 && keys[0] == (RedisKey)"ratelimit:node-7"),
            It.Is<RedisValue[]>(values =>
                (int)values[0] == 5 &&
                (double)values[1] >= 2.5 &&
                (double)values[3] >= 1.0),
            It.IsAny<CommandFlags>()), Times.Once);
    }
}
