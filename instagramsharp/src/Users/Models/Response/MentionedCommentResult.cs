using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class MentionedCommentResult
{
    [JsonProperty("comment_id")]
    public string? CommentId { get; set; }
}
