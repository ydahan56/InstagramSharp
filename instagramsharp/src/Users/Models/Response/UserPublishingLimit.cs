using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents a user's content publishing limit and current usage.
/// </summary>
public class UserPublishingLimit
{
    /// <summary>
    /// The number of publishing actions used within the current quota window.
    /// </summary>
    [JsonProperty("quota_usage")]
    public int? QuotaUsage { get; set; }

    /// <summary>
    /// The configuration describing the total publishing quota.
    /// </summary>
    [JsonProperty("config")]
    public UserPublishingLimitConfig? Config { get; set; }
}