namespace InstagramSharp.BusinessDiscovery.Models.Request;

public class BusinessDiscoveryRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account performing the query.
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Fields { get; set; } = "followers_count,media_count,biography,name";
}