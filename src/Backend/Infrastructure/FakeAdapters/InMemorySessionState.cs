using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

public class InMemorySessionState : ISessionState
{
    public ProcessId? TargetProcessId => null;

    public bool IsMonitoring => false;

    public void Start(ProcessId processId)
    {
        
    }

    public void Stop()
    {
        
    }
}