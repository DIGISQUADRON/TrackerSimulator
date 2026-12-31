using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using TrackerSimulator.Api.Endpoints;
using TrackerSimulator.Api.Services;
using TrackerSimulator.Contracts;

namespace TrackerSimulator.Api;

/// <summary>
/// Registers API, SignalR, storage, CORS, and observability services.
/// </summary>
public static class DependencyInjection
{
    public const string CorsPolicyName = "TrackerSimulatorCors";

    public static IServiceCollection AddTelemetryApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSerilog((sp, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(sp)
            .Enrich.FromLogContext());

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("TrackerSimulator.Api"))
            .WithTracing(tracing => tracing
                .AddSource(TelemetryDiagnostics.ActivitySourceName)
                .AddAspNetCoreInstrumentation()
                .AddConsoleExporter())
            .WithMetrics(metrics => metrics
                .AddMeter(TelemetryDiagnostics.MeterName)
                .AddAspNetCoreInstrumentation()
                .AddConsoleExporter());

        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicyName, policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                }
            });
        });

        services.AddSignalR();
        services.AddSingleton<ITelemetryStore, InMemoryTelemetryStore>();
        services.AddEndpoints(typeof(DependencyInjection).Assembly);

        return services;
    }
}
