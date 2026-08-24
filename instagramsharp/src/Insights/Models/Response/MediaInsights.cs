using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

/// <summary>
/// Represents the response returned when retrieving media insights.
/// </summary>
public class MediaInsights
{
    /// <summary>
    /// The list of insight data points returned for the requested metrics.
    /// </summary>
    [JsonProperty("data")]
    public List<InsightDatum> Data { get; set; } = [];
}
