using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

public class Hashtag
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("media_count")]
    public int? MediaCount { get; set; }
}
