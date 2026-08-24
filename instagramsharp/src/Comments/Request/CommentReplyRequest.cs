namespace InstagramSharp.Comments.Models.Request;

/// <summary>
/// Represents the parameters required to reply to a comment.
/// </summary>
public class CommentReplyRequest
{
    /// <summary>
    /// The ID of the comment to reply to.
    /// </summary>
    public string CommentId { get; set; } = default!;

    /// <summary>
    /// The text of the reply.
    /// </summary>
    public string Message { get; set; } = default!;
}
