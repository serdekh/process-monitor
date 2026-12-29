using Microsoft.Extensions.DependencyInjection;
using ProcessMonitor.Application.Interfaces;
using ProcessMonitor.Infrastructure.FakeAdapters;

namespace ProcessMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ISessionState, InMemorySessionState>();
        services.AddSingleton<IEventCollector, FakeEventCollector>();
        services.AddSingleton<ITelemetryEngine, FakeTelemetryEngine>();
        services.AddSingleton<ITelemetryStream, ChannelTelemetryStream>();
        
        return services;
    }
}