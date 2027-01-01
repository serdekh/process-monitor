using System;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ProcessMonitor.Application;
using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Contracts;
using static ProcessMonitor.Contracts.ProcessMonitor;

namespace ProcessMonitor.Server.Services;

public class ProcessMonitorService : ProcessMonitorBase
{
    private readonly MonitoringService _monitoring;
    private readonly ITelemetryStream _telemetryStream;

    public ProcessMonitorService(MonitoringService monitoring, ITelemetryStream telemetryStream)
    {
        _monitoring = monitoring;
        _telemetryStream = telemetryStream;
    }

    public override Task<PingReply> Ping(PingRequest request, ServerCallContext context)
    {
        return Task.FromResult(new PingReply { Message = "pong" });
    }

    public override Task<StartMonitoringReply> StartMonitoring(StartMonitoringRequest request, ServerCallContext context)
    {
        var result = _monitoring.Start(request.ProcessId);

        if (result.IsError)
        {
            return Task.FromResult(new StartMonitoringReply
            {
               Success = false,
               Error = result.FirstError.Description 
            });
        }

        return Task.FromResult(new StartMonitoringReply { Success = true });
    }

    public override Task<StopMonitoringReply> StopMonitoring(StopMonitoringRequest request, ServerCallContext context)
    {
        var result = _monitoring.Stop();

        if (result.IsError)
        {
            return Task.FromResult(new StopMonitoringReply
            {
                Success = false,
                Error = result.FirstError.Description
            });
        }

        return Task.FromResult(new StopMonitoringReply { Success = true });
    }

    public override Task<GetStatusReply> GetStatus(GetStatusRequest request, ServerCallContext context)
    {
        var (isMonitoring, processId) = _monitoring.GetStatus();

        return Task.FromResult(new GetStatusReply
        {
            IsMonitoring = isMonitoring,
            ProcessId = processId
        });
    }

    public override async Task StreamTelemetry(StreamTelemetryRequest request, IServerStreamWriter<TelemetrySnapshot> responseStream, ServerCallContext context)
    {
        await foreach (var snapshot in _telemetryStream.ReadAllAsync(context.CancellationToken))
        {
            await responseStream.WriteAsync(new TelemetrySnapshot
            { 
                ProcessId = snapshot.ProcessId.Value,
                TimestampUtc = snapshot.TimestampUtc.Millisecond // todo: this is a temporary solution
            });
        }
    }
}