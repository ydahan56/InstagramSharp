namespace InstagramSharp.Mentions.Models.Request;

/// <summary>
/// Represents the parameters required to reply to a mention on a comment or media item.
/// </summary>
public class MentionReplyRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The text of the reply.
    /// </summary>
    public string Message { get; set; } = default!;

    /// <summary>
    /// The ID of the mentioned comment to reply to, if replying to a comment.
    /// </summary>
    public string? CommentId { get; set; }

    /// <summary>
    /// The ID of the mentioned media item to reply to, if replying to a media caption mention.
    /// </summary>
    public string? MediaId { get; set; }
}