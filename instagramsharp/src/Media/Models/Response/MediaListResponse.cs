using Newtonsoft.Json;

namespace InstagramSharp.Media.Models.Response;

/// <summary>
/// Represents a paginated collection of media items.
/// </summary>
public class MediaListResponse
{
    /// <summary>
    /// The list of media items in the current page.
    /// </summary>
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];

    /// <summary>
    /// Pagination information for retrieving additional pages of media.
    /// </summary>
    [JsonProperty("paging")]
    public Paging? Paging { get; set; }
}

/// <summary>
/// Represents pagination information for a media list response.
/// </summary>
public class Paging
{
    /// <summary>
    /// The pagination cursors for the current page.
    /// </summary>
    [JsonProperty("cursors")]
    public Cursors? Cursors { get; set; }

    /// <summary>
    /// The URL for retrieving the next page of results.
    /// </summary>
    [JsonProperty("next")]
    public string? Next { get; set; }
}