using Ecomesh.Middleware;

namespace Ecomesh;

public class Program
{
static RateLimiter rateLimiter =new RateLimiter(10,1);

private static async Task tokenrefill()
{
    while (true)
    {
        rateLimiter.refill();
        await Task.Delay(1000);

    }
}

    public static void Main(string[] args)
    {
        
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        //later, just ensure the bucket is working for now
        //builder.Services.AddSingleton<RateLimiter>();

        var app = builder.Build();
        
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();   // Serves the generated OpenAPI JSON
            app.UseSwaggerUI(); // Serves the interactive web UI
        }
        app.UseMiddleware<Middleware.CorrelationIdmanager>();
        app.UseHttpsRedirection();
        
        app.UseAuthorization();
        // High-throughput Ingestion Endpoint
        //add async later
        app.MapPost("/api/telemetry", (Model.TelemetryPacket packet, ILogger<Program> logger) =>
            {
                // Basic validation guard
                if (string.IsNullOrWhiteSpace(packet.Id))
                {
                    return Results.BadRequest(new { error = "Id is required." });
                }
                
                if (!rateLimiter.canacceptrequest())
                {
                    return Results.StatusCode(StatusCodes.Status429TooManyRequests);
                }

                // Log ingestion (simulating pushing to a buffer/queue later)
                //example purposes
               
                
                logger.LogInformation("Ingested telemetry for Sensor {SensorId} at {Time}", packet.Id,
                    packet.timestamp);

                // Return Accepted (202) since high-throughput ingestion typically decouples write from response
                return Results.Accepted(string.Empty, new { status = "Queued", packet.Id });
            })
            .WithName("IngestTelemetry");
           // .WithOpenApi();
        
        Task.Run(tokenrefill);
        app.Run();
    }
}