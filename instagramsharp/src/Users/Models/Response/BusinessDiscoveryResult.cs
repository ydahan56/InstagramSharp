using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the result of a business discovery query for a user.
/// </summary>
public class BusinessDiscoveryResult
{
    /// <summary>
    /// The username of the discovered account.
    /// </summary>
    [JsonProperty("username")]
    public string? Username { get; set; }

    /// <summary>
    /// The ID of the discovered account.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The name of the discovered account.
    /// </summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The URL of the discovered account's profile picture.
    /// </summary>
    [JsonProperty("profile_picture_url")]
    public string? ProfilePictureUrl { get; set; }

    /// <summary>
    /// The website URL of the discovered account.
    /// </summary>
    [JsonProperty("website")]
    public string? Website { get; set; }
}
