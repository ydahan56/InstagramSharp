using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

public class MentionReplyResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
