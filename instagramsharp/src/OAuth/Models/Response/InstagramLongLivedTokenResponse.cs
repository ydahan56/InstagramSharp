using System.Text.Json.Serialization;

namespace InstagramSharp.Authentication;

/// <summary>
/// Represents the response returned after exchanging or refreshing a long-lived access token.
/// </summary>
public class InstagramLongLivedTokenResponse
{
    /// <summary>
    /// The long-lived access token.
    /// </summary>
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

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
