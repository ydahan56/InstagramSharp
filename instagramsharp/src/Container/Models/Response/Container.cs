using Newtonsoft.Json;

namespace InstagramSharp.Containers.Models.Response;

/// <summary>
/// Represents the status of a media container used for content publishing.
/// </summary>
public class Container
{
    /// <summary>
    /// The ID of the container.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The current status of the container (e.g., EXPIRED, ERROR, FINISHED, IN_PROGRESS, PUBLISHED).
    /// </summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>
    /// The status code of the container.
    /// </summary>
    [JsonProperty("status_code")]
    public string? StatusCode { get; set; }
}