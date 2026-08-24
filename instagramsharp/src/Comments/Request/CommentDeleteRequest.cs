namespace InstagramSharp.Comments.Models.Request;

/// <summary>
/// Represents the parameters required to delete a comment.
/// </summary>
public class CommentDeleteRequest
{
    /// <summary>
    /// The ID of the comment to delete.
    /// </summary>
    public string CommentId { get; set; } = default!;
}