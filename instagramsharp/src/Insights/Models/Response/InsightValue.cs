using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

/// <summary>
/// Represents a single value of an insight metric.
/// </summary>
public class InsightValue
{
    /// <summary>
    /// The recorded value of the metric.
    /// </summary>
    [JsonProperty("value")]
    public object? Value { get; set; }
}