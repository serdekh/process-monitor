using System.Threading;
using System.Threading.Tasks;
using ProcessMonitor.Application.Interfaces;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

public class FakeTelemetryEngine : ITelemetryEngine
{
    public Task RunAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(Task.CompletedTask);
    }
}