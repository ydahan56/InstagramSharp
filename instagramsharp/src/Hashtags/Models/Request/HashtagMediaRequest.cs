namespace InstagramSharp.Hashtags.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve media associated with a hashtag.
/// </summary>
public class HashtagMediaRequest
{
    /// <summary>
    /// The ID of the hashtag whose media should be retrieved.
    /// </summary>
    public string HashtagId { get; set; } = default!;

    /// <summary>
    /// The ID of the Instagram Professional Account performing the query.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve for each media item.
    /// </summary>
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}
