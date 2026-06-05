using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

public class MentionedMedia
{
    [JsonProperty("mentioned_media")]
    public MentionedMediaResult? MentionedMediaProp { get; set; }
}
