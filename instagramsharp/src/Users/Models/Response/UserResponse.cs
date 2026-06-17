using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class UserResponse
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("ig_id")]
    public long IgId { get; set; }

    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("biography")]
    public string Biography { get; set; } = string.Empty;

    [JsonProperty("profile_picture_url")]
    public string? ProfilePictureUrl { get; set; }

    [JsonProperty("followers_count")]
    public int FollowersCount { get; set; }

    [JsonProperty("follows_count")]
    public int FollowsCount { get; set; }

    [JsonProperty("media_count")]
    public int MediaCount { get; set; }

    [JsonProperty("website")]
    public string? Website { get; set; }

    [JsonProperty("shopping_product_tag_eligibility")]
    public bool? ShoppingProductTagEligibility { get; set; }
}