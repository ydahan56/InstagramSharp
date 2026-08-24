namespace InstagramSharp.Mentions.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a media item in which the account was mentioned.
/// </summary>
public class MentionedMediaGetRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The ID of the mentioned media item.
    /// </summary>
    public string MediaId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve.
    /// </summary>
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}
