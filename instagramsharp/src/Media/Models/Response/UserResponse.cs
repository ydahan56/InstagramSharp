using Newtonsoft.Json;

namespace InstagramSharp.User.Models.Response;

public class UserResponse
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("biography")]
    public string? Biography { get; set; }

    [JsonProperty("followers_count")]
    public int FollowersCount { get; set; }

    [JsonProperty("follows_count")]
    public int FollowsCount { get; set; }

    [JsonProperty("media_count")]
    public int MediaCount { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("profile_picture_url")]
    public string? ProfilePictureUrl { get; set; }
}