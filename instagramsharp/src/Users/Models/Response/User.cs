using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

/// <summary>
/// Represents a basic Instagram user profile.
/// </summary>
public class User
{
    /// <summary>
    /// The ID of the user.
    /// </summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>
    /// The username of the user.
    /// </summary>
    [JsonProperty("username")]
    public string? Username { get; set; }

    /// <summary>
    /// The display name of the user.
    /// </summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>
    /// The Instagram-scoped user ID.
    /// </summary>
    [JsonProperty("ig_id")]
    public string? IgId { get; set; }
}