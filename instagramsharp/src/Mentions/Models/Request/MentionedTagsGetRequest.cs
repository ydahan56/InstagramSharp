namespace InstagramSharp.Mentions.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve media items in which the account was tagged.
/// </summary>
public class MentionedTagsGetRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account.
    /// </summary>
    public string UserId { get; set; } = default!;
}
