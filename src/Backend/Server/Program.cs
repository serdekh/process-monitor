using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.DependencyInjection;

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

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGrpcService<ProcessMonitorService>();

app.Run();
