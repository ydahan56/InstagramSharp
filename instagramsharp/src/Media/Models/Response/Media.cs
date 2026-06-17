using Newtonsoft.Json;

namespace InstagramSharp.Media.Models.Response;

/// <summary>
/// Represents a single Instagram media object.
/// </summary>
public class Media
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("media_type")]
    public string MediaType { get; set; } = string.Empty; // IMAGE, VIDEO, CAROUSEL_ALBUM

    [JsonProperty("media_url")]
    public string MediaUrl { get; set; } = string.Empty;

    [JsonProperty("permalink")]
    public string Permalink { get; set; } = string.Empty;

    [JsonProperty("thumbnail_url")]
    public string? ThumbnailUrl { get; set; }

    [JsonProperty("caption")]
    public string? Caption { get; set; }

    [JsonProperty("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("children")]
    public MediaChildren? Children { get; set; }
}

public class MediaChildren
{
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];
}