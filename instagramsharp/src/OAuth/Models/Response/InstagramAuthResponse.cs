using System.Text.Json.Serialization;

namespace InstagramSharp.Authentication;

/// <summary>
/// Represents the response returned after exchanging an authorization code for an access token.
/// </summary>
public class InstagramAuthResponse
{
    /// <summary>
    /// The short-lived access token.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    /// <summary>
    /// The ID of the authorized Instagram user.
    /// </summary>
    [JsonPropertyName("user_id")]
    public string? UserId { get; set; }

    /// <summary>
    /// The type of the returned token.
    /// </summary>
    [JsonPropertyName("token_type")]
    public string? TokenType { get; set; }

    /// <summary>
    /// The number of seconds until the token expires.
    /// </summary>
    [JsonPropertyName("expires_in")]
    public int? ExpiresIn { get; set; }
}
