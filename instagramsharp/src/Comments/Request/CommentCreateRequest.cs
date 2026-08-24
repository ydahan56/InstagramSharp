namespace InstagramSharp.Comments.Models.Request;

/// <summary>
/// Represents the parameters required to create a comment on a media item.
/// </summary>
public class CommentCreateRequest
{
    /// <summary>
    /// The ID of the media item to comment on.
    /// </summary>
    public string MediaId { get; set; } = default!;

    /// <summary>
    /// The text of the comment.
    /// </summary>
    public string Message { get; set; } = default!;
}
