using Newtonsoft.Json;

namespace InstagramSharp.Insights.Models.Response;

public class InsightDatum
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("period")]
    public string? Period { get; set; }

    [JsonProperty("values")]
    public List<InsightValue> Values { get; set; } = [];
}
