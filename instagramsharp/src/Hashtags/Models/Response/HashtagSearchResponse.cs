using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

public class HashtagSearchResponse
{
    [JsonProperty("data")]
    public List<Hashtag> Data { get; set; } = [];
}
