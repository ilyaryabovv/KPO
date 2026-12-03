using FitnessCenter.Api.Repositories.Interfaces;

namespace FitnessCenter.Api.Infrastructure;

public sealed class FitnessSeedService(ISeedRepository seed) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        return seed.EnsureSeeded();
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
