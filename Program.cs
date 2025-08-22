 using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Threading.RateLimiting;
using ToDoApp.Application.Interfaces;
using ToDoApp.Application.Services;
using ToDoApp.Infrastructure.Data;
using ToDoApp.Infrastructure.Repositories;
using ToDoApp.Infrastructure.Repositories.Interfaces;
using ToDoApp.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ToDoApp API", Version = "v1" });
});

// Register DbContext
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TodoDb")));

// Register SoC layers
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();

// Add OpenAPI
builder.Services.AddOpenApi();

// Add logging
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
});
// Add response caching
builder.Services.AddResponseCaching();
// *******************************************
// ADD RATE LIMITING SERVICE CONFIGURATION
// *******************************************
builder.Services.AddRateLimiter(options =>
{
    // Define a global policy that applies to all endpoints
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        // Create a guaranteed non-null partition key
        string partitionKey = httpContext.User.Identity?.Name 
                              ?? httpContext.Connection.RemoteIpAddress?.ToString() 
                              ?? "anonymous"; // Fallback for edge cases

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: partitionKey, // Now this is definitely a string, not string?
            factory: partition => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 100, // 100 requests
                Window = TimeSpan.FromMinutes(1), // per 1 minute
                QueueLimit = 0 // Do not queue requests, just reject
            });
    });

    // Optional: You can also add specific policies for different endpoints
    options.AddFixedWindowLimiter("fixed", policy =>
    {
        policy.Window = TimeSpan.FromSeconds(10);
        policy.PermitLimit = 5; // 5 requests every 10 seconds
    });

    // Customize the response when rate limited
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsync(
            "Too many requests. Please try again later.", token);
    };
});

var app = builder.Build();

// *******************************************
// CONFIGURE THE HTTP REQUEST PIPELINE
// Middleware order is CRITICAL
// *******************************************

// Swagger should be early to document all endpoints
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Custom Exception Handling Middleware (early to catch all exceptions)
app.UseExceptionMiddleware();

// Rate Limiting Middleware - Place after exception handling but before heavy middleware
app.UseRateLimiter();

// Other standard middleware
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapOpenApi();

app.Run();