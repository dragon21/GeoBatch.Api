using GeoBatch.Api.Interfaces;

namespace GeoBatch.Api.Services;

public class BatchWorker : BackgroundService
{
    private readonly ILogger<BatchWorker> _logger;
    private readonly IServiceProvider _provider;
    private readonly IBatchQueue _queue;

    public BatchWorker(ILogger<BatchWorker> logger, IServiceProvider provider, IBatchQueue queue)
    {
        _logger = logger;
        _provider = provider;
        _queue = queue;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BatchWorker started.");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_queue.TryDequeue(out var batchId))
                {
                    using var scope = _provider.CreateScope();
                    var svc = scope.ServiceProvider.GetRequiredService<IGeoService>();
                    _logger.LogInformation("Processing batch {BatchId}", batchId);
                    await svc.ProcessBatchAsync(batchId, stoppingToken);
                }
                else
                {
                    await Task.Delay(250, stoppingToken);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in BatchWorker loop");
                await Task.Delay(1000, stoppingToken);
            }
        }
        _logger.LogInformation("BatchWorker stopped.");
    }
}
