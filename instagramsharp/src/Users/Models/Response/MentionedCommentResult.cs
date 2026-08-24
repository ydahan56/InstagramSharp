using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the result of a mentioned comment lookup for a user.
/// </summary>
public class MentionedCommentResult
{
    /// <summary>
    /// The ID of the mentioned comment.
    /// </summary>
    [JsonProperty("comment_id")]
    public string? CommentId { get; set; }
}
