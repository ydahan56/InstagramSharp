namespace InstagramSharp.Comments.Models.Request;

/// <summary>
/// Represents the parameters required to list comments on a media item.
/// </summary>
public class CommentListRequest
{
    /// <summary>
    /// The ID of the media item whose comments should be listed.
    /// </summary>
    public string MediaId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve for each comment.
    /// </summary>
    public string? Fields { get; set; } = "id,text,timestamp,username";

    /// <summary>
    /// The maximum number of comments to return.
    /// </summary>
    public int? Limit { get; set; }

    /// <summary>
    /// The pagination cursor for retrieving results after a given comment.
    /// </summary>
    public string? After { get; set; }

    /// <summary>
    /// The pagination cursor for retrieving results before a given comment.
    /// </summary>
    public string? Before { get; set; }
}
