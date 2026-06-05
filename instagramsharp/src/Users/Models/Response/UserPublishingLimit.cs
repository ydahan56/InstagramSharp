using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class UserPublishingLimit
{
    [JsonProperty("quota_usage")]
    public int? QuotaUsage { get; set; }

    [JsonProperty("config")]
    public UserPublishingLimitConfig? Config { get; set; }
}