using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the result of a mentioned media lookup for a user.
/// </summary>
public class MentionedMediaResult
{
    /// <summary>
    /// The ID of the mentioned media item.
    /// </summary>
    [JsonProperty("media_id")]
    public string? MediaId { get; set; }
}