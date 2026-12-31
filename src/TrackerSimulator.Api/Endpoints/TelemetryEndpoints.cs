using System.Diagnostics.Metrics;
using Microsoft.AspNetCore.SignalR;
using TrackerSimulator.Api.Hubs;
using TrackerSimulator.Api.Services;
using TrackerSimulator.Contracts;

namespace TrackerSimulator.Api.Endpoints;

/// <summary>
/// Maps Minimal API endpoints for telemetry ingestion, snapshot retrieval, and trail management.
/// </summary>
public sealed class TelemetryEndpoints : IEndpoint
{
    private static readonly Counter<long> PacketsIngestedCounter =
        TelemetryDiagnostics.Meter.CreateCounter<long>("telemetry.ingested");

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/telemetry");

        group.MapPost("", IngestTelemetryAsync);
        group.MapGet("", GetTelemetrySnapshot);
        group.MapDelete("trails", ClearTelemetryTrailsAsync);
    }

    private static async Task<IResult> IngestTelemetryAsync(
        TrackerTelemetry telemetry,
        ITelemetryStore store,
        IHubContext<TelemetryHub> hubContext,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(telemetry.DeviceId))
        {
            return Results.BadRequest(new { error = "DeviceId is required." });
        }

        using var activity = TelemetryDiagnostics.ActivitySource.StartActivity("telemetry.ingest");
        activity?.SetTag("tracker.device_id", telemetry.DeviceId);
        activity?.SetTag("tracker.sequence_number", telemetry.SequenceNumber);

        var state = store.Upsert(telemetry);
        PacketsIngestedCounter.Add(1, new KeyValuePair<string, object?>("device_id", telemetry.DeviceId));

        await hubContext.Clients.All.SendAsync(
            TelemetryHub.TelemetryUpdatedMethod,
            state,
            cancellationToken);

        return Results.Accepted($"/api/telemetry/{telemetry.DeviceId}", new
        {
            telemetry.DeviceId,
            telemetry.SequenceNumber
        });
    }

    private static IResult GetTelemetrySnapshot(ITelemetryStore store) =>
        Results.Ok(store.GetSnapshot());

    private static async Task<IResult> ClearTelemetryTrailsAsync(
        ITelemetryStore store,
        IHubContext<TelemetryHub> hubContext,
        CancellationToken cancellationToken)
    {
        store.ClearTrails();
        await hubContext.Clients.All.SendAsync(TelemetryHub.TrailsClearedMethod, cancellationToken);
        return Results.NoContent();
    }
}
