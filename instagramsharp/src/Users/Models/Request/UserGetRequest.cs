namespace InstagramSharp.Users.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve a user's profile.
/// </summary>
public class UserGetRequest
{
    /// <summary>
    /// The ID of the user to retrieve.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve.
    /// </summary>
    public string? Fields { get; set; } = "id,username,name,ig_id";
}
