using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

/// <summary>
/// Represents the result of a mentioned comment lookup.
/// </summary>
public class MentionedCommentResult
{
    /// <summary>
    /// The ID of the mentioned comment.
    /// </summary>
    [JsonProperty("comment_id")]
    public string? CommentId { get; set; }
}
