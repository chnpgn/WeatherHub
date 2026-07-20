using WeatherHub.Api.Models;
using WeatherHub.Api.Services;

public class LoggingWeatherProvider : IWeatherProvider
{
    private readonly IWeatherProvider _inner;
    private readonly ILogger<LoggingWeatherProvider> _logger;

    public LoggingWeatherProvider(IWeatherProvider inner, ILogger<LoggingWeatherProvider> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(string city)
    {
        _logger.LogInformation("Logging weather for {City}", city);

        var weather = await _inner.GetWeatherAsync(city);

        _logger.LogInformation("Completed Logging weather for {City}", city);

        return weather;
    }
}