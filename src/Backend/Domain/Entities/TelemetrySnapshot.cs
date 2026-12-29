using System;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Domain.Entities;

public sealed record TelemetrySnapshot(ProcessId ProcessId, DateTime TimestampUtc /*, metrics */);