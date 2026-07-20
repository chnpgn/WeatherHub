using Microsoft.Extensions.Caching.Memory;
using WeatherHub.Api.Models;
using WeatherHub.Api.Services;

public class FallbackWeatherProvider : IWeatherProvider
{
    private readonly IWeatherProvider _inner;
    private readonly IMemoryCache _cache;
    private readonly ILogger<HttpWeatherProvider> _logger;

    public FallbackWeatherProvider(IWeatherProvider inner, IMemoryCache cache, ILogger<HttpWeatherProvider> logger)
    {
        _inner = inner;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(string city)
    {
        try
        {
            _logger.LogInformation("Fallback check for {City}", city);

            var weather = await _inner.GetWeatherAsync(city);

            _logger.LogInformation("Fallback check Completed for {City}", city);

            return weather;
        }
        catch (Exception ex)
        {
            {
                var key = $"weather:{city.ToLower()}";

                if (_cache.TryGetValue(key, out WeatherResponse? weather))
                {
                    _logger.LogWarning(ex, "Provider failed. Returning cached weather for {City}", city);

                    return weather;
                }

                throw;
            }
        }
    }
}