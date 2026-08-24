namespace InstagramSharp.Media.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a single media item.
/// </summary>
public class MediaGetRequest
{
    /// <summary>
    /// The ID of the media item to retrieve.
    /// </summary>
    public string MediaId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve.
    /// </summary>
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp,username";
}
