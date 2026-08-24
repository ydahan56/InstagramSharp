namespace InstagramSharp.Users.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a comment in which a user was mentioned.
/// </summary>
public class UserMentionedCommentGetRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The ID of the mentioned comment.
    /// </summary>
    public string CommentId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve.
    /// </summary>
    public string? Fields { get; set; } = "id,text,timestamp,username";
}
