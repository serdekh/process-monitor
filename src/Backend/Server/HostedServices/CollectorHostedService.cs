using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using ProcessMonitor.Application.Interfaces;

namespace ProcessMonitor.Server.HostedServices;

public sealed class CollectorHostedService(IEventCollector collector) : BackgroundService
{
    private readonly IEventCollector _collector = collector;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        return _collector.StartAsync(stoppingToken);
    }
}