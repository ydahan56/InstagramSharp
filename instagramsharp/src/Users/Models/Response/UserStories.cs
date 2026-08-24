using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents the response returned when retrieving a user's active stories.
/// </summary>
public class UserStories
{
    /// <summary>
    /// The list of active story media items.
    /// </summary>
    [JsonProperty("data")]
    public List<StoryMedia> Data { get; set; } = [];
}
