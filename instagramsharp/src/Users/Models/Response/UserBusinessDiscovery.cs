using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the response returned from a business discovery lookup for a user.
/// </summary>
public class UserBusinessDiscovery
{
    /// <summary>
    /// The discovered business account data.
    /// </summary>
    [JsonProperty("business_discovery")]
    public BusinessDiscoveryResult? BusinessDiscovery { get; set; }
}
