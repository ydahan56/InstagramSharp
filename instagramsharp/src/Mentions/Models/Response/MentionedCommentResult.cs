using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

public class MentionedCommentResult
{
    [JsonProperty("comment_id")]
    public string? CommentId { get; set; }
}
