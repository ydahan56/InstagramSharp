namespace InstagramSharp.Insights.Models.Request;

public class MediaInsightsGetRequest
{
    public string MediaId { get; set; } = default!;
    public string? Metric { get; set; }
    public string? Period { get; set; }
}
