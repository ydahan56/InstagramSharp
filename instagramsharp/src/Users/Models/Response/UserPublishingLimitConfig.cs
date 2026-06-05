using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class UserPublishingLimitConfig
{
    [JsonProperty("quota_total")]
    public int? QuotaTotal { get; set; }
}
