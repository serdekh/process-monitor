using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Domain.Entities;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

public class ChannelTelemetryStream : ITelemetryStream
{
    public async IAsyncEnumerable<TelemetrySnapshot> ReadAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await Task.Run(() =>
        {
            return new TelemetrySnapshot(
                new ProcessId(1),
                DateTime.UtcNow
            ); 
        });

        yield return new TelemetrySnapshot(
            new ProcessId(1),
            DateTime.UtcNow
        ); 
    }
}