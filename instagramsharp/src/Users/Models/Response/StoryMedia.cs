using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents a single Instagram story media item belonging to a user.
/// </summary>
public class StoryMedia
{
    /// <summary>
    /// The ID of the story media item.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The caption of the story media item.
    /// </summary>
    [JsonProperty("caption")]
    public string? Caption { get; set; }

    /// <summary>
    /// The type of the story media item (e.g., IMAGE, VIDEO).
    /// </summary>
    [JsonProperty("media_type")]
    public string? MediaType { get; set; }

    /// <summary>
    /// The URL of the story media item.
    /// </summary>
    [JsonProperty("media_url")]
    public string? MediaUrl { get; set; }

    /// <summary>
    /// A permanent URL to the story media item.
    /// </summary>
    [JsonProperty("permalink")]
    public string? Permalink { get; set; }

    /// <summary>
    /// The timestamp when the story media item was published.
    /// </summary>
    [JsonProperty("timestamp")]
    public string? Timestamp { get; set; }
}
