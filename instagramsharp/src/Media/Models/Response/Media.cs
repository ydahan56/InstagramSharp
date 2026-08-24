using Newtonsoft.Json;

namespace InstagramSharp.Media.Models.Response;

/// <summary>
/// Represents a single Instagram media object.
/// </summary>
public class Media
{
    /// <summary>
    /// The ID of the media item.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The type of the media item (IMAGE, VIDEO, or CAROUSEL_ALBUM).
    /// </summary>
    [JsonProperty("media_type")]
    public string MediaType { get; set; } = string.Empty; // IMAGE, VIDEO, CAROUSEL_ALBUM

    /// <summary>
    /// The URL of the media item.
    /// </summary>
    [JsonProperty("media_url")]
    public string MediaUrl { get; set; } = string.Empty;

    /// <summary>
    /// A permanent URL to the media item.
    /// </summary>
    [JsonProperty("permalink")]
    public string Permalink { get; set; } = string.Empty;

    /// <summary>
    /// The URL of the media item's thumbnail, present for video media.
    /// </summary>
    [JsonProperty("thumbnail_url")]
    public string? ThumbnailUrl { get; set; }

    /// <summary>
    /// The caption of the media item.
    /// </summary>
    [JsonProperty("caption")]
    public string? Caption { get; set; }

    /// <summary>
    /// The timestamp when the media item was published.
    /// </summary>
    [JsonProperty("timestamp")]
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// The username of the media item's owner.
    /// </summary>
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// The child media items, present for carousel albums.
    /// </summary>
    [JsonProperty("children")]
    public MediaChildren? Children { get; set; }
}

/// <summary>
/// Represents the collection of child media items in a carousel album.
/// </summary>
public class MediaChildren
{
    /// <summary>
    /// The list of child media items.
    /// </summary>
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];
}