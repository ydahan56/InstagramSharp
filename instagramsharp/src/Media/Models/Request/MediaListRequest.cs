namespace InstagramSharp.Media.Models.Request;

public class MediaListRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account or Instagram Business Account.
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// A comma-separated list of fields to retrieve for each media object.
    /// </summary>
    public string Fields { get; set; } = "id,media_type,media_url,permalink,thumbnail_url,caption,timestamp,username";

    /// <summary>
    /// The maximum number of media items to return.
    /// </summary>
    public int? Limit { get; set; }

    /// <summary>
    /// The pagination cursor for retrieving results before a given media item.
    /// </summary>
    public string? Before { get; set; }

    /// <summary>
    /// The pagination cursor for retrieving results after a given media item.
    /// </summary>
    public string? After { get; set; }
}