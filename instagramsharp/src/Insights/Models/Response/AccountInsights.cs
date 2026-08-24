using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

/// <summary>
/// Represents the response returned when retrieving account insights.
/// </summary>
public class AccountInsights
{
    /// <summary>
    /// The list of insight data points returned for the requested metrics.
    /// </summary>
    [JsonProperty("data")]
    public List<InsightDatum> Data { get; set; } = [];
}
