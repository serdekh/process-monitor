using System.Threading;
using System.Threading.Tasks;

namespace ProcessMonitor.Application.Interfaces;

public interface ITelemetryEngine
{
    Task RunAsync(CancellationToken cancellationToken);
}