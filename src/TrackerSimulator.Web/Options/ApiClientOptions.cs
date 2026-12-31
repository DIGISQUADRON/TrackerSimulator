namespace TrackerSimulator.Web.Options;

public sealed class ApiClientOptions
{
    public const string SectionName = "Api";

    /// <summary>
    /// Base URL used by the Blazor Server host to reach TrackerSimulator.Api (loopback in production).
    /// </summary>
    public string InternalBaseUrl { get; set; } = "http://localhost:5200";

    /// <summary>
    /// Base URL used by the browser (empty in production so relative /api/... paths go through Nginx).
    /// </summary>
    public string PublicBaseUrl { get; set; } = "";
}
