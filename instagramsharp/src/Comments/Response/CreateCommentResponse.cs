using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

/// <summary>
/// Represents the response returned after creating a comment or reply.
/// </summary>
public class CreateCommentResponse
{
    /// <summary>
    /// The ID of the created comment or reply.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}