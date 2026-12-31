using Microsoft.AspNetCore.HttpOverrides;
using Serilog;
using TrackerSimulator.Api;
using TrackerSimulator.Api.Endpoints;
using TrackerSimulator.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTelemetryApiServices(builder.Configuration);

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseSerilogRequestLogging();
app.UseCors(DependencyInjection.CorsPolicyName);

app.MapEndpoints();
app.MapHub<TelemetryHub>("/api/hubs/telemetry");

app.Run();
