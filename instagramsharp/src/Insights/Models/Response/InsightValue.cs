using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

public class InsightValue
{
    [JsonProperty("value")]
    public object? Value { get; set; }
}