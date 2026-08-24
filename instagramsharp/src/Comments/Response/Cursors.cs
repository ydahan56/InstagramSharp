using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

/// <summary>
/// Represents pagination cursors for navigating a collection of results.
/// </summary>
public class Cursors
{
    /// <summary>
    /// The cursor pointing to the beginning of the current page.
    /// </summary>
    [JsonProperty("before")]
    public string? Before { get; set; }

    /// <summary>
    /// The cursor pointing to the end of the current page.
    /// </summary>
    [JsonProperty("after")]
    public string? After { get; set; }
}
