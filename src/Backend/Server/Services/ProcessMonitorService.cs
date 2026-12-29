using System.Threading.Tasks;
using Grpc.Core;
using ProcessMonitor.Contracts;
using static ProcessMonitor.Contracts.ProcessMonitor;

namespace ProcessMonitor.Server.Services;

public class ProcessMonitorService : ProcessMonitorBase
{
    public override Task<PingReply> Ping(PingRequest request, ServerCallContext context)
    {
        var reply = new PingReply { Message = "if you see it from the stub, you did it!" };
        return Task.FromResult(reply);
    }
}