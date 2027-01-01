using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

using Coravel;

using Tilework.Core.Persistence;
using Tilework.Core.Interfaces;

namespace Tilework.Core.Services;

public sealed class CoreInitializer : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CoreInitializer> _logger;

    public CoreInitializer(ILogger<CoreInitializer> logger,
                           IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Initiating startup for module: Core");
        await using var scope = _serviceProvider.CreateAsyncScope();

        _logger.LogInformation($"Running migrations for context: TileworkContext");
        var dbContext = scope.ServiceProvider.GetRequiredService<TileworkContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);

        scope.ServiceProvider.ConfigureEvents();

        var containerManager = scope.ServiceProvider.GetRequiredService<IContainerManager>();
        containerManager.Initialize();
    }


    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}