using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;
using ProcessMonitor.Application;
using ProcessMonitor.Infrastructure;
using ProcessMonitor.Server.HostedServices;
using ProcessMonitor.Server.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenNamedPipe("ProcessMonitor.Server", pipeOptions =>
    {
        pipeOptions.Protocols = HttpProtocols.Http2;
    });
});

// TODO: Add single user constraint
builder.WebHost.UseNamedPipes();

builder.Services.AddGrpc();
builder.Services.AddInfrastructure();
builder.Services.AddSingleton<MonitoringService>();
builder.Services.AddHostedService<CollectorHostedService>();
builder.Services.AddHostedService<EngineHostedService>();

var app = builder.Build();

app.MapGrpcService<ProcessMonitorService>();

app.Run();
