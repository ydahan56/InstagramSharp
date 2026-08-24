namespace InstagramSharp.Users.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a user's content publishing limit.
/// </summary>
public class UserPublishingLimitGetRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account whose publishing limit should be retrieved.
    /// </summary>
    public string UserId { get; set; } = default!;
}
