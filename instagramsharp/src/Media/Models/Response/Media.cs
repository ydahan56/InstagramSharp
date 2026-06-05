using Newtonsoft.Json;

namespace InstagramSharp.Media.Models.Response;

public class MediaData
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("caption")]
    public string? Caption { get; set; }

    [JsonProperty("media_type")]
    public string? MediaType { get; set; }

    [JsonProperty("media_url")]
    public string? MediaUrl { get; set; }

    [JsonProperty("permalink")]
    public string? Permalink { get; set; }

    [JsonProperty("timestamp")]
    public string? Timestamp { get; set; }

    [JsonProperty("username")]
    public string? Username { get; set; }
}