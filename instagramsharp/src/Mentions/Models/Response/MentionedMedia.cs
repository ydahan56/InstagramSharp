using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

/// <summary>
/// Represents the response returned when retrieving a mentioned media item.
/// </summary>
public class MentionedMedia
{
    /// <summary>
    /// The result containing the mentioned media item's ID.
    /// </summary>
    [JsonProperty("mentioned_media")]
    public MentionedMediaResult? MentionedMediaProp { get; set; }
}
