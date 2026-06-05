using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

public class MediaInsights
{
    [JsonProperty("data")]
    public List<InsightDatum> Data { get; set; } = [];
}
