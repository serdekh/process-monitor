using System;
using System.Threading;
using System.Threading.Tasks;
using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Domain.Entities;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

public class FakeTelemetryEngine : ITelemetryEngine
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var snapshot = new TelemetrySnapshot(ProcessId.CreateUnsafe(1), DateTime.UtcNow);
        
            await TelemetryChannel.Instances.Writer.WriteAsync(snapshot, cancellationToken);

            await Task.Delay(1000, cancellationToken);
        }
    }
}