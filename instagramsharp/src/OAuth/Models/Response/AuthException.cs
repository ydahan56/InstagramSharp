namespace InstagramSharp.Authentication;

public class AuthException : Exception
{
    public string? RawResponse { get; }

    public AuthException(string message, string? rawResponse = null) : base(message)
    {
        RawResponse = rawResponse;
    }
}