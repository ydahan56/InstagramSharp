using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class UserBusinessDiscovery
{
    [JsonProperty("business_discovery")]
    public BusinessDiscoveryResult? BusinessDiscovery { get; set; }
}
