namespace InstagramSharp.Comments.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a single comment.
/// </summary>
public class CommentGetRequest
{
    /// <summary>
    /// The ID of the comment to retrieve.
    /// </summary>
    public string CommentId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve.
    /// </summary>
    public string? Fields { get; set; } = "id,text,timestamp,username";
}
