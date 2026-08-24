using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents a detailed Instagram user profile.
/// </summary>
public class UserResponse
{
    /// <summary>
    /// The ID of the user.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The Instagram-scoped user ID.
    /// </summary>
    [JsonProperty("ig_id")]
    public long IgId { get; set; }

    /// <summary>
    /// The username of the user.
    /// </summary>
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// The display name of the user.
    /// </summary>
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The biography text of the user.
    /// </summary>
    [JsonProperty("biography")]
    public string Biography { get; set; } = string.Empty;

    /// <summary>
    /// The URL of the user's profile picture.
    /// </summary>
    [JsonProperty("profile_picture_url")]
    public string? ProfilePictureUrl { get; set; }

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
    /// The website URL associated with the user's account.
    /// </summary>
    [JsonProperty("website")]
    public string? Website { get; set; }

    /// <summary>
    /// Indicates whether the user is eligible to tag shopping products.
    /// </summary>
    [JsonProperty("shopping_product_tag_eligibility")]
    public bool? ShoppingProductTagEligibility { get; set; }
}