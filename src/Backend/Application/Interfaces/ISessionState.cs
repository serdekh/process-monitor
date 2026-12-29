using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Application.Interfaces;

public interface ISessionState
{
    ProcessId? TargetProcessId { get; }
    bool IsMonitoring { get; }
    void Start(ProcessId processId);
    void Stop();
}