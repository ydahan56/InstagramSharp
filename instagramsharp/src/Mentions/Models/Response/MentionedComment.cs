using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

/// <summary>
/// Represents the response returned when retrieving a mentioned comment.
/// </summary>
public class MentionedComment
{
    /// <summary>
    /// The result containing the mentioned comment's ID.
    /// </summary>
    [JsonProperty("mentioned_comment")]
    public MentionedCommentResult? MentionedCommentProp { get; set; }
}
