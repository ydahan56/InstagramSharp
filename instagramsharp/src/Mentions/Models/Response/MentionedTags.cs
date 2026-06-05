using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

public class MentionedTags
{
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];
}
