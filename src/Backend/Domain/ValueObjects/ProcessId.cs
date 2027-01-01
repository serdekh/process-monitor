using System;
using ErrorOr;
namespace ProcessMonitor.Domain.ValueObjects;

public readonly record struct ProcessId
{
    private readonly int _value = 0;

    private ProcessId(int Value)
    {
        _value = Value;
    }

    public static ErrorOr<ProcessId> Create(int id)
    {
        if (id < 0)
        {
            return Error.Unexpected(code: "Corrupted process id", description: "Process id cannot be less than 0");    
        }

        return new ProcessId(id);
    }

    // Temporary, just to avoid unwrapping in the ChannelTelemetryStream class
    public static ProcessId CreateUnsafe(int id)
    {
        return new ProcessId(id);
    }

    public override string ToString() => _value.ToString();
}