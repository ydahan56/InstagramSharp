using Newtonsoft.Json;

namespace InstagramSharp.BusinessDiscovery.Models.Response;

public class BusinessDiscoveryResponse
{
    [JsonProperty("business_discovery")]
    public BusinessDiscoveryData BusinessDiscovery { get; set; } = new();

    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
}

public class BusinessDiscoveryData
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("biography")]
    public string Biography { get; set; } = string.Empty;

    [JsonProperty("followers_count")]
    public int FollowersCount { get; set; }

    [JsonProperty("media_count")]
    public int MediaCount { get; set; }

    [JsonProperty("website")]
    public string Website { get; set; } = string.Empty;
    
    // Nested media could be added here if requested in Fields
}