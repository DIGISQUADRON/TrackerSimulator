namespace TrackerSimulator.Contracts;

public sealed record GeoPoint(
    double Latitude,
    double Longitude,
    double AltitudeMeters,
    long SequenceNumber,
    double SpeedKmh,
    DateTimeOffset TimestampUtc,
    LocationAddress? Address = null);

public sealed record DeviceTelemetryState(
    TrackerTelemetry Latest,
    IReadOnlyList<GeoPoint> Trail,
    DateTimeOffset ReceivedAtUtc);
