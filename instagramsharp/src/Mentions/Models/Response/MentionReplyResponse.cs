using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

/// <summary>
/// Represents the response returned after replying to a mention.
/// </summary>
public class MentionReplyResponse
{
    /// <summary>
    /// The ID of the created reply.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
