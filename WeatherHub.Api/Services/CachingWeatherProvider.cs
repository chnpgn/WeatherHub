using Microsoft.Extensions.Caching.Memory;
using WeatherHub.Api.Models;
using WeatherHub.Api.Services;

public class CachingWeatherProvider : IWeatherProvider
{
    private readonly IWeatherProvider _inner;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachingWeatherProvider> _logger;

    public CachingWeatherProvider(IWeatherProvider inner, IMemoryCache cache, ILogger<CachingWeatherProvider> logger)
    {
        _inner = inner;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(string city)
    {
        var key = $"weather:{city.ToLower()}";

        if (_cache.TryGetValue(key, out WeatherResponse? weather))
        {
            _logger.LogInformation("Cache [HIT] for {City}", city);
            
            WeatherMetrics.CacheHits.Add(1);

            return weather;
        }

        _logger.LogInformation("Cache [MISS] for {City}", city);

        WeatherMetrics.CacheMisses.Add(1);

        weather = await _inner.GetWeatherAsync(city);

        if (weather != null)
        {
            _cache.Set(key, weather, TimeSpan.FromMinutes(5));

            _logger.LogInformation("Cache [SET] for {City}", city);
        }

        return weather;
    }
}