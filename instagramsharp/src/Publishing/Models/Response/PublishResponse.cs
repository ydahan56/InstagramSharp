using Newtonsoft.Json;

namespace InstagramSharp.Publishing.Models.Response;

/// <summary>
/// Represents the response returned after publishing a media container.
/// </summary>
public class PublishResponse
{
    /// <summary>
    /// The ID of the published media item.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
