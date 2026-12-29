using System.Threading;
using System.Threading.Tasks;
using ProcessMonitor.Application.Interfaces;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

public class FakeEventCollector : IEventCollector
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(Task.CompletedTask);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(Task.CompletedTask);
    }
}