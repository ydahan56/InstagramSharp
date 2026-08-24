using Newtonsoft.Json;

namespace InstagramSharp.Publishing.Models.Response;

/// <summary>
/// Represents the response returned after creating a media container.
/// </summary>
public class ContainerCreateResponse
{
    /// <summary>
    /// The ID of the created media container.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
