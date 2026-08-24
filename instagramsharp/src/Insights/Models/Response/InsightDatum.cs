using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

/// <summary>
/// Represents a single insight metric and its values.
/// </summary>
public class InsightDatum
{
    /// <summary>
    /// The name of the metric.
    /// </summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The aggregation period of the metric.
    /// </summary>
    [JsonProperty("period")]
    public string? Period { get; set; }

    /// <summary>
    /// The values recorded for this metric.
    /// </summary>
    [JsonProperty("values")]
    public List<InsightValue> Values { get; set; } = [];
}
