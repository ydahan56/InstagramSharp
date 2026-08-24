using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

/// <summary>
/// Represents an Instagram hashtag.
/// </summary>
public class Hashtag
{
    /// <summary>
    /// The ID of the hashtag.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The name of the hashtag (without the leading #).
    /// </summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The total number of media items tagged with this hashtag.
    /// </summary>
    [JsonProperty("media_count")]
    public int? MediaCount { get; set; }
}
