using Ecomesh.Middleware;
using StackExchange.Redis;
namespace Ecomesh;

public class Program
{
    
    public static void Main(string[] args)
    {
        
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddAuthorization();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        //later, just ensure the bucket is working for now. DONE
        //builder.Services.AddSingleton<RateLimiter>();

        
        //redis init
        var redisConnectionString = builder.Configuration.GetConnectionString("Redis") 
                                    ?? throw new InvalidOperationException("Redis connection string is missing.");

        builder.Services.AddSingleton<IConnectionMultiplexer>(
            ConnectionMultiplexer.Connect(redisConnectionString)
        );
        
        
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
                
               

                // Log ingestion (simulating pushing to a buffer/queue later)
                //example purposes
               
                
                logger.LogInformation("Ingested telemetry for Sensor {SensorId} at {Time}", packet.Id,
                    packet.timestamp);

                // Return Accepted (202) since high-throughput ingestion typically decouples write from response
                return Results.Accepted(string.Empty, new { status = "Queued", packet.Id });
            })
            .WithName("IngestTelemetry");
           // .WithOpenApi();
        
        app.Run();
    }
}