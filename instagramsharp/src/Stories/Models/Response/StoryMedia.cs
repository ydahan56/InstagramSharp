using Newtonsoft.Json;

namespace InstagramSharp.Stories.Models.Response;

public class StoryMedia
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
}