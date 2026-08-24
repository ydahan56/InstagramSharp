namespace InstagramSharp.Publishing.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a media container's publishing status.
/// </summary>
public class ContainerStatusRequest
{
    /// <summary>
    /// The ID of the container to check.
    /// </summary>
    public string ContainerId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve.
    /// </summary>
    public string? Fields { get; set; } = "id,status,status_code";
}