namespace InstagramSharp.Comments.Models.Request;

/// <summary>
/// Represents the parameters required to list replies to a comment.
/// </summary>
public class CommentRepliesRequest
{
    /// <summary>
    /// The ID of the parent comment whose replies should be listed.
    /// </summary>
    public string CommentId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve for each reply.
    /// </summary>
    public string? Fields { get; set; } = "id,text,timestamp,username";

    /// <summary>
    /// The maximum number of replies to return.
    /// </summary>
    public int? Limit { get; set; }

    /// <summary>
    /// The pagination cursor for retrieving results after a given reply.
    /// </summary>
    public string? After { get; set; }

    /// <summary>
    /// The pagination cursor for retrieving results before a given reply.
    /// </summary>
    public string? Before { get; set; }
}
