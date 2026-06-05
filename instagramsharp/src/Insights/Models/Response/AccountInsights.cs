using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

public class AccountInsights
{
    [JsonProperty("data")]
    public List<InsightDatum> Data { get; set; } = [];
}
