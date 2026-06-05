using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

public class HashtagMedia
{
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];
}
