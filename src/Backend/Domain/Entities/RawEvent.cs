using System;
using ProcessMonitor.Domain.Enums;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Domain.Entities;

public sealed record RawEvent(ProcessId ProcessId, RawEventKind RawEventKind, DateTime TimestampUtc /*, payload */);