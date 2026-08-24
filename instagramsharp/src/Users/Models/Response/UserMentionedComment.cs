using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the response returned when retrieving a mentioned comment for a user.
/// </summary>
public class UserMentionedComment
{
    /// <summary>
    /// The result containing the mentioned comment's ID.
    /// </summary>
    [JsonProperty("mentioned_comment")]
    public MentionedCommentResult? MentionedComment { get; set; }
}
