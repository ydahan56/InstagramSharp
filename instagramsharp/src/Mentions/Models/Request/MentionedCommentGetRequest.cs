namespace InstagramSharp.Mentions.Models.Request;

public class MentionedCommentGetRequest
{
    public string UserId { get; set; } = default!;
    public string CommentId { get; set; } = default!;
    public string? Fields { get; set; } = "id,text,timestamp,username";
}
