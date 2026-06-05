using Newtonsoft.Json;

namespace InstagramSharp.BusinessDiscovery.Models.Response;

public class BusinessDiscoveryResponse
{
    [JsonProperty("business_discovery")]
    public BusinessDiscoveryResult? BusinessDiscovery { get; set; }
}
