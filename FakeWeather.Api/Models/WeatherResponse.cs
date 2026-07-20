namespace FakeWeather.Api.Models;

public class WeatherResponse
{
    public string City { get; set; } = "";
    public int Temperature { get; set; }
    public int Humidity { get; set; }
    public string Condition { get; set; } = "";
    public DateTime Timestamp { get; set; }
}