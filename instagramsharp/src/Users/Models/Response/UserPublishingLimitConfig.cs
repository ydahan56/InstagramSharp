using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the configuration of a user's content publishing quota.
/// </summary>
public class UserPublishingLimitConfig
{
    /// <summary>
    /// The total number of publishing actions allowed within the quota window.
    /// </summary>
    [JsonProperty("quota_total")]
    public int? QuotaTotal { get; set; }
}
