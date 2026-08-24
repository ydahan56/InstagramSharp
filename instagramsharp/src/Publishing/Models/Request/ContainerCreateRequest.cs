namespace InstagramSharp.Publishing.Models.Request;

/// <summary>
/// Represents the parameters required to create a media container for publishing.
/// </summary>
public class ContainerCreateRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account that will own the published media.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The URL of the image to publish, if the media is an image.
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// The URL of the video to publish, if the media is a video.
    /// </summary>
    public string? VideoUrl { get; set; }

    /// <summary>
    /// The caption for the published media.
    /// </summary>
    public string? Caption { get; set; }

    /// <summary>
    /// The type of media being created (e.g., IMAGE, VIDEO, CAROUSEL, REELS).
    /// </summary>
    public string? MediaType { get; set; }

    /// <summary>
    /// A comma-separated list of child container IDs, used when creating a carousel album.
    /// </summary>
    public string? Children { get; set; }

    /// <summary>
    /// Indicates whether this container is a child item of a carousel album.
    /// </summary>
    public string? IsCarouselItem { get; set; }
}
