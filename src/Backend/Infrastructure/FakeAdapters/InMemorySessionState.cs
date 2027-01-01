using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Infrastructure.FakeAdapters;

public class InMemorySessionState : ISessionState
{
    private readonly object _gate = new();
    private ProcessId? _target;
    private bool _isMonitoring = false;

    public ProcessId? TargetProcessId
    {
        get { lock (_gate) return _target; }
    }

    public bool IsMonitoring 
    {
        get { lock (_gate) return _isMonitoring; }
    }

    public void Start(ProcessId processId)
    {
        lock (_gate)
        {
            _target = processId;
            _isMonitoring = true;
        }
    }

    public void Stop()
    {
        lock (_gate)
        {
            _target = null;
            _isMonitoring = false;
        }
    }
}