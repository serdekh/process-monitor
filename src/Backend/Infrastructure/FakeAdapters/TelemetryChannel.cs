using System.Threading.Channels;
using ProcessMonitor.Domain.Entities;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

internal static class TelemetryChannel
{
    public static readonly Channel<TelemetrySnapshot> Instances 
        = Channel.CreateUnbounded<TelemetrySnapshot>();
}