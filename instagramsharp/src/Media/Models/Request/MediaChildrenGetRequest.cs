namespace InstagramSharp.Media.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve child media items of a carousel album.
/// </summary>
public class MediaChildrenGetRequest
{
    /// <summary>
    /// The ID of the parent media item.
    /// </summary>
    public string MediaId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve for each child media item.
    /// </summary>
    public string? Fields { get; set; } = "id,media_type,media_url,permalink";
}