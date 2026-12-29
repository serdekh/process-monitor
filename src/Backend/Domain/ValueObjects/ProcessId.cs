using System;

namespace ProcessMonitor.Domain.ValueObjects;

public readonly record struct ProcessId
{
    public ProcessId(int Value) { ArgumentOutOfRangeException.ThrowIfNegativeOrZero(Value); }
}