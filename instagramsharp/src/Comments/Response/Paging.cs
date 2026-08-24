using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

/// <summary>
/// Represents pagination information for a collection response.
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

    /// <summary>
    /// The URL for retrieving the previous page of results.
    /// </summary>
    [JsonProperty("previous")]
    public string? Previous { get; set; }
}
