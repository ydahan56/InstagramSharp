namespace InstagramSharp.Insights.Models.Request;

public class AccountInsightsGetRequest
{
    public string UserId { get; set; } = default!;
    public string? Metric { get; set; } = "impressions,reach,profile_views";
    public string? Period { get; set; } = "day";
}