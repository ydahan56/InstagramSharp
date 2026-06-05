using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

public class MentionedMediaResult
{
    [JsonProperty("media_id")]
    public string? MediaId { get; set; }
}
