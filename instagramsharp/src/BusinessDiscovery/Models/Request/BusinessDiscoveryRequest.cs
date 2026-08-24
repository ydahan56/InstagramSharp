namespace InstagramSharp.BusinessDiscovery.Models.Request;

public class BusinessDiscoveryRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account performing the query.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// The username of the Instagram account to discover.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// The comma-separated list of fields to retrieve for the discovered account.
    /// </summary>
    public string Fields { get; set; } = "followers_count,media_count,biography,name";
}