using Newtonsoft.Json;

namespace InstagramSharp.BusinessDiscovery.Models.Response;

/// <summary>
/// Represents the response returned from a business discovery lookup.
/// </summary>
public class BusinessDiscoveryResponse
{
    /// <summary>
    /// The discovered business account data.
    /// </summary>
    [JsonProperty("business_discovery")]
    public BusinessDiscoveryData BusinessDiscovery { get; set; } = new();

    /// <summary>
    /// The ID of the querying Instagram Professional Account.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
}

/// <summary>
/// Represents the public profile data of a discovered Instagram business account.
/// </summary>
public class BusinessDiscoveryData
{
    /// <summary>
    /// The ID of the discovered account.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The name of the discovered account.
    /// </summary>
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The username of the discovered account.
    /// </summary>
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// The biography text of the discovered account.
    /// </summary>
    [JsonProperty("biography")]
    public string Biography { get; set; } = string.Empty;

    /// <summary>
    /// The number of followers of the discovered account.
    /// </summary>
    [JsonProperty("followers_count")]
    public int FollowersCount { get; set; }

    /// <summary>
    /// The number of media items published by the discovered account.
    /// </summary>
    [JsonProperty("media_count")]
    public int MediaCount { get; set; }

    /// <summary>
    /// The website URL of the discovered account.
    /// </summary>
    [JsonProperty("website")]
    public string Website { get; set; } = string.Empty;

    // Nested media could be added here if requested in Fields
}