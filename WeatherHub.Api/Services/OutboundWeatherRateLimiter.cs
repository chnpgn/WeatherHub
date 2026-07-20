using System.Threading.RateLimiting;

namespace WeatherHub.Api.Services;

public class OutboundWeatherRateLimiter
{
    public TokenBucketRateLimiter Limiter { get; } =
        new(new TokenBucketRateLimiterOptions
        {
            TokenLimit = 5,
            TokensPerPeriod = 5,
            ReplenishmentPeriod = TimeSpan.FromMinutes(1),
            QueueLimit = 20,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            AutoReplenishment = true
        });
}