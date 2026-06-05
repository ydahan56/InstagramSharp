namespace InstagramSharp.Mentions.Models.Request;

public class MentionReplyRequest
{
    public string UserId { get; set; } = default!;
    public string Message { get; set; } = default!;
    public string? CommentId { get; set; }
    public string? MediaId { get; set; }
}