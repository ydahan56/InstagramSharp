using Newtonsoft.Json;

namespace InstagramSharp.BusinessDiscovery.Models.Response;

public class BusinessDiscoveryResult
{
    [JsonProperty("username")]
    public string? Username { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("profile_picture_url")]
    public string? ProfilePictureUrl { get; set; }

    [JsonProperty("website")]
    public string? Website { get; set; }
}