using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

/// <summary>
/// Represents a collection of media items associated with a hashtag.
/// </summary>
public class HashtagMedia
{
    /// <summary>
    /// The list of media items.
    /// </summary>
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];
}
