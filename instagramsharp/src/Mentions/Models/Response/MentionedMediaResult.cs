using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

/// <summary>
/// Represents the result of a mentioned media lookup.
/// </summary>
public class MentionedMediaResult
{
    /// <summary>
    /// The ID of the mentioned media item.
    /// </summary>
    [JsonProperty("media_id")]
    public string? MediaId { get; set; }
}
