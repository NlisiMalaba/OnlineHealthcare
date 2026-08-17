using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HealthPlatform.Infrastructure.Search;

public sealed class ElasticsearchIndexInitializerHostedService(
    IServiceProvider serviceProvider,
    IOptions<ElasticsearchOptions> options,
    ILogger<ElasticsearchIndexInitializerHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!options.Value.EnsureIndicesOnStartup)
        {
            logger.LogDebug("Elasticsearch index initialization is disabled.");
            return;
        }

        if (string.IsNullOrWhiteSpace(options.Value.Uri))
        {
            logger.LogDebug("Elasticsearch URI is not configured; skipping index initialization.");
            return;
        }

        using var scope = serviceProvider.CreateScope();
        var indexManager = scope.ServiceProvider.GetRequiredService<IElasticsearchIndexManager>();

        try
        {
            await indexManager.EnsureIndicesCreatedAsync(cancellationToken);
            logger.LogInformation("Elasticsearch search indices are ready.");
        }
        catch (Exception ex)
        {
            // Search is derived, not the system of record — do not block API startup (Scalar, bookings, auth).
            logger.LogError(
                ex,
                "Elasticsearch index initialization failed; search will be degraded until Elasticsearch is healthy.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
