using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

/// <summary>
/// Represents a comment on an Instagram media item.
/// </summary>
public class Comment
{
    /// <summary>
    /// The ID of the comment.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The text content of the comment.
    /// </summary>
    [JsonProperty("text")]
    public string? Text { get; set; }

    /// <summary>
    /// The timestamp when the comment was created.
    /// </summary>
    [JsonProperty("timestamp")]
    public string? Timestamp { get; set; }

    /// <summary>
    /// The username of the comment's author.
    /// </summary>
    [JsonProperty("username")]
    public string? Username { get; set; }
}
