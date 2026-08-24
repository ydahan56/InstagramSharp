using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

/// <summary>
/// Represents a media item associated with a hashtag.
/// </summary>
public class Media
{
    /// <summary>
    /// The ID of the media item.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The caption of the media item.
    /// </summary>
    [JsonProperty("caption")]
    public string? Caption { get; set; }

    /// <summary>
    /// The type of the media item (e.g., IMAGE, VIDEO, CAROUSEL_ALBUM).
    /// </summary>
    [JsonProperty("media_type")]
    public string? MediaType { get; set; }

    /// <summary>
    /// The URL of the media item.
    /// </summary>
    [JsonProperty("media_url")]
    public string? MediaUrl { get; set; }

    /// <summary>
    /// A permanent URL to the media item.
    /// </summary>
    [JsonProperty("permalink")]
    public string? Permalink { get; set; }

    /// <summary>
    /// The timestamp when the media item was published.
    /// </summary>
    [JsonProperty("timestamp")]
    public string? Timestamp { get; set; }
}