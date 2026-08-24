namespace InstagramSharp.Authentication;

/// <summary>
/// Represents an error that occurred during Instagram OAuth authentication.
/// </summary>
public class AuthException : Exception
{
    /// <summary>
    /// The raw response content returned by Instagram, if available.
    /// </summary>
    public string? RawResponse { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="rawResponse">The raw response content returned by Instagram, if available.</param>
    public AuthException(string message, string? rawResponse = null) : base(message)
    {
        RawResponse = rawResponse;
    }
}