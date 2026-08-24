using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

/// <summary>
/// Represents the response returned when retrieving media items in which the account was tagged.
/// </summary>
public class MentionedTags
{
    /// <summary>
    /// The list of media items in which the account was tagged.
    /// </summary>
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];
}
