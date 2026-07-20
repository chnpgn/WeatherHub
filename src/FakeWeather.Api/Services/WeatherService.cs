using FakeWeather.Api.Models;

namespace FakeWeather.Api.Services;

public class WeatherService
{
    private readonly Random _random = new();

    private static readonly HashSet<string> SupportedCities =
    [
        "Nairobi",
        "Mombasa",
        "Kisumu",
        "Nakuru"
    ];

    //public WeatherResponse GetWeather(string city)
    //{
    //    return new WeatherResponse
    //    {
    //        City = city,
    //        Temperature = _random.Next(18, 36),
    //        Humidity = _random.Next(30, 90),
    //        Condition = RandomCondition(),
    //        Timestamp = DateTime.UtcNow
    //    };
    //}

    public async Task<WeatherResponse> GetWeatherAsync(string city)
    {
        //Step 1 - Simulate Network Delay
        //await Task.Delay(_random.Next(500, 3000));

        //Step 2 - Simulate Random Failures
        if (_random.Next(100) < 20)
        {
            throw new Exception("Weather provider is unavailable.");
        }

        //Step 4 - Restrict Supported Cities
        if (!SupportedCities.Contains(city))
        {
            throw new KeyNotFoundException("City not found.");
        }

        return new WeatherResponse
        {
            City = city,
            Temperature = _random.Next(18, 36),
            Humidity = _random.Next(30, 90),
            Condition = RandomCondition(),
            Timestamp = DateTime.UtcNow
        };
    }

    private string RandomCondition()
    {
        string[] conditions =
        {
            "Sunny",
            "Cloudy",
            "Rainy",
            "Stormy",
            "Windy"
        };

        return conditions[_random.Next(conditions.Length)];
    }
}