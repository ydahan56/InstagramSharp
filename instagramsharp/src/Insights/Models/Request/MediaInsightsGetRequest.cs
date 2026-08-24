namespace InstagramSharp.Insights.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve media insights.
/// </summary>
public class MediaInsightsGetRequest
{
    /// <summary>
    /// The ID of the media item to retrieve insights for.
    /// </summary>
    public string MediaId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of metrics to retrieve.
    /// </summary>
    public string? Metric { get; set; }

    /// <summary>
    /// The time period for which to aggregate the metrics.
    /// </summary>
    public string? Period { get; set; }
}
