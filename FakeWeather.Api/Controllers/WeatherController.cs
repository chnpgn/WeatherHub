using FakeWeather.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FakeWeather.Api.Controllers;

[ApiController]
[EnableRateLimiting("WeatherPolicy")]
[Route("weather")]
public class WeatherController(WeatherService weatherService) : ControllerBase
{
    private readonly WeatherService _weatherService = weatherService;

    //[HttpGet("{city}")]
    //public IActionResult GetWeather(string city)
    //{
    //    var weather = _weatherService.GetWeather(city);

    //    return Ok(weather);
    //}

    //[HttpGet("{city}")]
    //public async Task<IActionResult> GetWeather(string city)
    //{
    //    var weather = await _weatherService.GetWeatherAsync(city);

    //    return Ok(weather);
    //}

    [HttpGet("{city}")]
    public async Task<IActionResult> GetWeather(string city)
    {
        //Step 3 - Better Error Handling
        try
        {
            var weather = await _weatherService.GetWeatherAsync(city);

            return Ok(weather);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new
            {
                message = ex.Message
            });
        }
    }
}