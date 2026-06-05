using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

public class RecentHashtagsResponse
{
    [JsonProperty("data")]
    public List<Hashtag> Data { get; set; } = [];
}
