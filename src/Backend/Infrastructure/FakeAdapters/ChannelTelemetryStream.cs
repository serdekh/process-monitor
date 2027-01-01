using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ErrorOr;
using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Domain.Entities;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

public class ChannelTelemetryStream : ITelemetryStream
{
    public async IAsyncEnumerable<TelemetrySnapshot> ReadAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var item in TelemetryChannel.Instances.Reader.ReadAllAsync(cancellationToken))
        {
            yield return item;
        }
    }
}