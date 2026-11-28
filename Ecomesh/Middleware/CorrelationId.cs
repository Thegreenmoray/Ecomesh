using Ecomesh.Model;

namespace Ecomesh.Middleware;

//is a singleton
public sealed class CorrelationIdmanager

{
 
    
    private readonly RequestDelegate _next;
   
   
   public CorrelationIdmanager(RequestDelegate next)
    {
        _next = next;
    }
   
    public async Task InvokeAsync(HttpContext context)
    {     //This is simliar to a dictionary
        if (!context.Request.Headers.TryGetValue("X-Correlation-Id", out var xCorrelationId))
        {
            xCorrelationId = Guid.NewGuid().ToString();
            context.Request.Headers["X-Correlation-Id"] = xCorrelationId;
        }

        //use this id to vaildate data
           context.Response.OnStarting(() =>
           {
               context.Response.Headers["X-Correlation-Id"] = xCorrelationId;
               return Task.CompletedTask;
           });

           //System.Console.WriteLine("Went throgh");   
        //if a request is unauthorized, cut it off.
        await _next(context);
    }
}
