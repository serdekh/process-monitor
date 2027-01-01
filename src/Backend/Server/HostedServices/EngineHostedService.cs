using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using ProcessMonitor.Application.Interfaces;

namespace ProcessMonitor.Server.HostedServices;

public sealed class EngineHostedService(ITelemetryEngine engine) : BackgroundService
{
    private readonly ITelemetryEngine _engine = engine;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return _engine.RunAsync(stoppingToken);
    }
}