using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

public class Comment
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("text")]
    public string? Text { get; set; }

    [JsonProperty("timestamp")]
    public string? Timestamp { get; set; }

    [JsonProperty("username")]
    public string? Username { get; set; }
}
