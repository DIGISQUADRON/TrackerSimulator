using Microsoft.Extensions.Options;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using TrackerSimulator.Contracts;
using TrackerSimulator.Web.Options;
using TrackerSimulator.Web.Services;

namespace TrackerSimulator.Web;

/// <summary>
/// Registers Blazor presentation, API client, and observability services for the web host.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddTelemetryWebServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSerilog((sp, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(sp)
            .Enrich.FromLogContext());

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("TrackerSimulator.Web"))
            .WithTracing(tracing => tracing
                .AddSource(TelemetryDiagnostics.ActivitySourceName)
                .AddAspNetCoreInstrumentation()
                .AddConsoleExporter())
            .WithMetrics(metrics => metrics
                .AddMeter(TelemetryDiagnostics.MeterName)
                .AddAspNetCoreInstrumentation()
                .AddConsoleExporter());

        services
            .AddOptions<ApiClientOptions>()
            .BindConfiguration(ApiClientOptions.SectionName);

        services.AddHttpClient<TelemetryApiClient>((sp, client) =>
        {
            var apiOptions = sp.GetRequiredService<IOptions<ApiClientOptions>>().Value;
            client.BaseAddress = new Uri(apiOptions.InternalBaseUrl.TrimEnd('/'));
        });

        services
            .AddRazorComponents()
            .AddInteractiveServerComponents();

        return services;
    }
}
