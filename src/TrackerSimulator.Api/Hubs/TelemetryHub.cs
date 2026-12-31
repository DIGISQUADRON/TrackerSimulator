using Microsoft.AspNetCore.SignalR;

namespace TrackerSimulator.Api.Hubs;

/// <summary>
/// SignalR hub that broadcasts real-time tracker telemetry updates to connected clients.
/// </summary>
public sealed class TelemetryHub : Hub
{
    public const string TelemetryUpdatedMethod = "TelemetryUpdated";
    public const string TrailsClearedMethod = "TrailsCleared";
}
