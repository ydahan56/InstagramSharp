using Newtonsoft.Json;

namespace InstagramSharp.User.Models.Response;

/// <summary>
/// Represents an Instagram user's profile information.
/// </summary>
public class UserResponse
{
    /// <summary>
    /// The ID of the user.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The username of the user.
    /// </summary>
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// The biography text of the user.
    /// </summary>
    [JsonProperty("biography")]
    public string? Biography { get; set; }

    /// <summary>
    /// The number of followers the user has.
    /// </summary>
    [JsonProperty("followers_count")]
    public int FollowersCount { get; set; }

    /// <summary>
    /// The number of accounts the user follows.
    /// </summary>
    [JsonProperty("follows_count")]
    public int FollowsCount { get; set; }

    /// <summary>
    /// The number of media items the user has published.
    /// </summary>
    [JsonProperty("media_count")]
    public int MediaCount { get; set; }

    /// <summary>
    /// The display name of the user.
    /// </summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The URL of the user's profile picture.
    /// </summary>
    [JsonProperty("profile_picture_url")]
    public string? ProfilePictureUrl { get; set; }
}