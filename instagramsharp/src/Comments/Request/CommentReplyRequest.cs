namespace InstagramSharp.Comments.Models.Request;

public class CommentReplyRequest
{
    public string CommentId { get; set; } = default!;
    public string Message { get; set; } = default!;
}
