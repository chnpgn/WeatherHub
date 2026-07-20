using System.Diagnostics;

public class TimingHandler : DelegatingHandler
{
    private readonly ILogger<TimingHandler> _logger;

    public TimingHandler(ILogger<TimingHandler> logger)
    {
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        var response = await base.SendAsync(request, cancellationToken);

        stopwatch.Stop();

        _logger.LogInformation("HTTP {Method} {Url} completed in {ElapsedMilliseconds} ms with status {StatusCode}",
            request.Method,
            request.RequestUri,
            stopwatch.ElapsedMilliseconds,
            (int)response.StatusCode);

        return response;
    }
}