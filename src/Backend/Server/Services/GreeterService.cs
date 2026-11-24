using System.Threading.Tasks;
using Grpc.Core;
using ProcessMonitor.Contracts;

namespace ProcessMonitor.Server.Services;

public class GreeterService : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        var result = new HelloReply
        {
            Message = $"hello from gRPC! ({request.Name})"
        };

        return Task.FromResult(result);
    }
}