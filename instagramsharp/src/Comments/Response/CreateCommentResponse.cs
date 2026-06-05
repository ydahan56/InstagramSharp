using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

public class CreateCommentResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}