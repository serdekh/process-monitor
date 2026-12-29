using System.Threading;
using System.Threading.Tasks;

namespace ProcessMonitor.Application.Interfaces;

public interface IEventCollector
{
    Task StartAsync(CancellationToken cancellationToken);
    Task StopAsync(CancellationToken cancellationToken);
}