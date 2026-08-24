namespace InstagramSharp.Publishing.Models.Request;

/// <summary>
/// Represents the parameters required to publish a previously created media container.
/// </summary>
public class PublishRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account publishing the media.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The ID of the media container to publish.
    /// </summary>
    public string CreationId { get; set; } = default!;
}
