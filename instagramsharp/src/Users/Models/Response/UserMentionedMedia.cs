using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the response returned when retrieving a mentioned media item for a user.
/// </summary>
public class UserMentionedMedia
{
    /// <summary>
    /// The result containing the mentioned media item's ID.
    /// </summary>
    [JsonProperty("mentioned_media")]
    public MentionedMediaResult? MentionedMedia { get; set; }
}
