using System.Net.Http.Json;
using TrackerSimulator.Contracts;

namespace TrackerSimulator.Web.Services;

/// <summary>
/// Server-side HTTP client for querying and managing telemetry state on TrackerSimulator.Api.
/// </summary>
public sealed class TelemetryApiClient(HttpClient httpClient, ILogger<TelemetryApiClient> logger)
{
    public async Task<IReadOnlyList<DeviceTelemetryState>> GetSnapshotAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await httpClient.GetFromJsonAsync<IReadOnlyList<DeviceTelemetryState>>(
                "/api/telemetry",
                cancellationToken);
            return result ?? [];
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to fetch telemetry snapshot from API.");
            return [];
        }
    }

    public async Task ClearTrailsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.DeleteAsync("/api/telemetry/trails", cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to clear telemetry trails via API.");
        }
    }
}
