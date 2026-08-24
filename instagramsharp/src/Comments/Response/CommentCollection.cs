using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

/// <summary>
/// Represents a paginated collection of comments.
/// </summary>
public class CommentCollection
{
    /// <summary>
    /// The list of comments in the current page.
    /// </summary>
    [JsonProperty("data")]
    public List<Comment> Data { get; set; } = [];

    /// <summary>
    /// Pagination information for retrieving additional pages of comments.
    /// </summary>
    [JsonProperty("paging")]
    public Paging? Paging { get; set; }
}
