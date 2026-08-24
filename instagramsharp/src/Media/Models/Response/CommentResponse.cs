using Newtonsoft.Json;
using InstagramSharp.Media.Models.Response;

namespace InstagramSharp.Comments.Models.Response;

/// <summary>
/// Represents a comment on a media item, including engagement details.
/// </summary>
public class CommentResponse
{
    /// <summary>
    /// The ID of the comment.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// The text content of the comment.
    /// </summary>
    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// The timestamp when the comment was created.
    /// </summary>
    [JsonProperty("timestamp")]
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// The username of the comment's author.
    /// </summary>
    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// The number of likes the comment has received.
    /// </summary>
    [JsonProperty("like_count")]
    public int LikeCount { get; set; }

    /// <summary>
    /// Indicates whether the comment is hidden.
    /// </summary>
    [JsonProperty("hidden")]
    public bool IsHidden { get; set; }

    /// <summary>
    /// The replies made to this comment.
    /// </summary>
    [JsonProperty("replies")]
    public CommentListResponse? Replies { get; set; }
}

/// <summary>
/// Represents a paginated collection of comments.
/// </summary>
public class CommentListResponse
{
    /// <summary>
    /// The list of comments in the current page.
    /// </summary>
    [JsonProperty("data")]
    public List<CommentResponse> Data { get; set; } = [];

    /// <summary>
    /// Pagination information for retrieving additional pages of comments.
    /// </summary>
    [JsonProperty("paging")]
    public Paging? Paging { get; set; }
}