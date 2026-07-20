using Microsoft.AspNetCore.Mvc;
using WeatherHub.Api.Services;

namespace WeatherHub.Controllers;

[ApiController]
[Route("weather")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherProvider _weatherProvider;

    public WeatherController(IWeatherProvider weatherProvider)
    {
        _weatherProvider = weatherProvider;
    }

    [HttpGet("{city}")]
    public async Task<IActionResult> Get(string city)
    {
        var weather = await _weatherProvider.GetWeatherAsync(city);

        if (weather is null)
            return NotFound();

        return Ok(weather);
    }
}