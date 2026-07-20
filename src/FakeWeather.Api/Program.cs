using FakeWeather.Api.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddSingleton<WeatherService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRateLimiter(options =>
{
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode =
            StatusCodes.Status429TooManyRequests;

        context.HttpContext.Response.Headers.RetryAfter = "60";

        await context.HttpContext.Response.WriteAsJsonAsync(
            new
            {
                message = "Rate limit exceeded. Retry after 60 seconds."
            },
            cancellationToken);
    };

    //// One single bucket for everyone.
    //options.AddFixedWindowLimiter("WeatherPolicy", limiterOptions =>
    //{
    //    limiterOptions.PermitLimit = 5;
    //    limiterOptions.Window = TimeSpan.FromMinutes(1);
    //    limiterOptions.QueueLimit = 0;
    //});

    //// IP partitioning
    //options.AddPolicy("WeatherPolicy", httpContext =>
    //{
    //    var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    //    return RateLimitPartition.GetFixedWindowLimiter(
    //        partitionKey: ip,

    //        factory: _ => new FixedWindowRateLimiterOptions
    //        {
    //            PermitLimit = 5,

    //            Window = TimeSpan.FromMinutes(1),

    //            QueueLimit = 0,

    //            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
    //        });
    //});

    // API Key partitioning
    options.AddPolicy("WeatherPolicy", httpContext =>
    {
        var apiKey =
            httpContext.Request.Headers["X-Api-Key"].FirstOrDefault()
            ?? "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(
            apiKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst
            });
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // Generates the spec at "/openapi/v1.json"

    // Wire up Swagger UI to read the native .NET OpenAPI endpoint
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
        options.RoutePrefix = "swagger"; // Opens at /swagger
    });
}

//app.UseHttpsRedirection();
app.UseRateLimiter();
app.MapControllers();

app.Run();