using WeatherHub.Api.Models;

namespace WeatherHub.Api.Services
{
    public interface IWeatherProvider
    {
        Task<WeatherResponse?> GetWeatherAsync(string city);
    }
}
