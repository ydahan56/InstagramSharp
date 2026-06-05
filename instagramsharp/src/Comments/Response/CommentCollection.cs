using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

public class CommentCollection
{
    [JsonProperty("data")]
    public List<Comment> Data { get; set; } = [];

    [JsonProperty("paging")]
    public Paging? Paging { get; set; }
}
