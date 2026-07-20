using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using System.Diagnostics;
using WeatherHub.Api.Middleware;
using WeatherHub.Api.Services;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] " +
        "[{CorrelationId}] " +
        "{Message:lj}" +
        "{NewLine}{Exception}")
    .WriteTo.File("logs/weatherhub-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

//builder.Services.AddHttpClient();

builder.Services.AddHttpClient<HttpWeatherProvider>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5204/");
    client.Timeout = TimeSpan.FromSeconds(20);
    client.DefaultRequestHeaders.Add("X-Api-Key", "weatherhub");
})
.AddHttpMessageHandler<CorrelationIdHandler>()
.AddHttpMessageHandler<TimingHandler>()
.AddStandardResilienceHandler();

builder.Services.AddScoped<CachingWeatherProvider>();
builder.Services.AddScoped<FallbackWeatherProvider>();
builder.Services.AddScoped<LoggingWeatherProvider>();

builder.Services.AddScoped<IWeatherProvider>(sp =>
{
    var http = sp.GetRequiredService<HttpWeatherProvider>();
    var cache = ActivatorUtilities.CreateInstance<CachingWeatherProvider>(sp, http);
    var fallback = ActivatorUtilities.CreateInstance<FallbackWeatherProvider>(sp, cache);
    var logging = ActivatorUtilities.CreateInstance<LoggingWeatherProvider>(sp, fallback);

    return logging;
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<CorrelationIdHandler>();
builder.Services.AddTransient<TimingHandler>();

//builder.Services.AddScoped<WeatherProviderService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<OutboundWeatherRateLimiter>();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(
            serviceName: builder.Environment.ApplicationName,
            serviceVersion: "1.0.0"))
    .WithTracing(tracing =>
    {
        tracing
            .SetSampler(new AlwaysOnSampler())
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri("http://localhost:4317");
                options.Protocol = OtlpExportProtocol.Grpc;
            });
    })
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddMeter("WeatherHub")
            .AddOtlpExporter();
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
        options.RoutePrefix = "swagger"; // Opens at /swagger
    });
}

//app.UseHttpsRedirection();
app.MapControllers();
app.UseMiddleware<CorrelationIdMiddleware>();

app.MapGet("/trace", () =>
{
    var activity = Activity.Current;

    return Results.Ok(new
    {
        TraceId = activity?.TraceId.ToString(),
        SpanId = activity?.SpanId.ToString(),
        ParentId = activity?.ParentSpanId.ToString()
    });
});

app.Run();

