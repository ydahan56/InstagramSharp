namespace InstagramSharp.Users.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a user's active stories.
/// </summary>
public class UserStoriesGetRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account whose stories should be retrieved.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve for each story.
    /// </summary>
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}
