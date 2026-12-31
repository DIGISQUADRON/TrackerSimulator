using TrackerSimulator.Contracts;

namespace TrackerSimulator.Api.Services;

public interface ITelemetryStore
{
    event Action<DeviceTelemetryState>? TelemetryUpdated;

    DeviceTelemetryState Upsert(TrackerTelemetry telemetry);

    IReadOnlyList<DeviceTelemetryState> GetSnapshot();

    void ClearTrails();
}
