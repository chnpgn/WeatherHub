using System.Diagnostics.Metrics;

public static class WeatherMetrics
{
    public static readonly Meter Meter =
        new("WeatherHub");

    public static readonly Counter<int> CacheHits =
        Meter.CreateCounter<int>("weather.cache.hit");

    public static readonly Counter<int> CacheMisses =
        Meter.CreateCounter<int>("weather.cache.miss");

    public static readonly Counter<int> ProviderCalls =
        Meter.CreateCounter<int>("weather.provider.calls");

    public static readonly Histogram<double> ProviderLatency =
        Meter.CreateHistogram<double>(
            "weather.provider.duration",
            unit: "ms");
}