using System.Diagnostics;
using WeatherHub.Api.Models;
using WeatherHub.Api.Services;

public class HttpWeatherProvider : IWeatherProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpWeatherProvider> _logger;

    public HttpWeatherProvider(HttpClient httpClient, ILogger<HttpWeatherProvider> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(string city)
    {
        _logger.LogInformation("Calling provider for {City}", city);

        WeatherMetrics.ProviderCalls.Add(1);

        var stopwatch = Stopwatch.StartNew();

        var weather = await _httpClient.GetFromJsonAsync<WeatherResponse>($"weather/{city}");

        _logger.LogInformation("Provider returned weather for {City}", city);

        stopwatch.Stop();

        WeatherMetrics.ProviderLatency.Record(stopwatch.Elapsed.TotalMilliseconds);

        return weather;
    }
}