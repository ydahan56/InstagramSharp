namespace InstagramSharp.Insights.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve account insights.
/// </summary>
public class AccountInsightsGetRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account to retrieve insights for.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of metrics to retrieve.
    /// </summary>
    public string? Metric { get; set; } = "impressions,reach,profile_views";

    /// <summary>
    /// The time period for which to aggregate the metrics.
    /// </summary>
    public string? Period { get; set; } = "day";
}