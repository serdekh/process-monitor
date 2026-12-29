using System.Collections.Generic;
using System.Threading;
using ProcessMonitor.Domain.Entities;

namespace ProcessMonitor.Application.Interfaces;

public interface ITelemetryStream
{
    IAsyncEnumerable<TelemetrySnapshot> ReadAllAsync(CancellationToken cancellationToken);
}