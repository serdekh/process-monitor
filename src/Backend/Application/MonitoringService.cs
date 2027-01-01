using ErrorOr;
using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Domain.ValueObjects;

namespace ProcessMonitor.Application;

public sealed class MonitoringService
{
    private readonly ISessionState _session;

    public MonitoringService(ISessionState session)
    {
        _session = session;
    }

    public ErrorOr<Success> Start(int processId)
    {

        if (processId < 0)
        {
            return Error.Validation("ProcessId.Invalid", "Process id cannot be less than zero");
        }

        if (_session.IsMonitoring)
        {
            return Error.Conflict("Session.AlreadyStarted", "Monitoring is already running");
        }

        var id = ProcessId.CreateUnsafe(processId);
        _session.Start(id);

        return Result.Success;
    }

    public ErrorOr<Success> Stop()
    {
        if (!_session.IsMonitoring)
        {
            return Error.Conflict("Session.NotStarted", "Monitoring is not running");
        }

        _session.Stop();
        return Result.Success;
    }

    public (bool IsMonitoring, int ProcessId) GetStatus()
    {
        return (_session.IsMonitoring, _session.TargetProcessId?.Value ?? 0);
    }
}