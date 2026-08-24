namespace InstagramSharp.Users.Models.Request;

/// <summary>
/// Represents the parameters required to perform a business discovery lookup for a user.
/// </summary>
public class UserBusinessDiscoveryGetRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account performing the query.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The username of the Instagram account to discover.
    /// </summary>
    public string Username { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve for the discovered account.
    /// </summary>
    public string? Fields { get; set; } = "id,username,name,profile_picture_url,website";
}
