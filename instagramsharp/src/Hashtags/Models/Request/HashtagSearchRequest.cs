namespace InstagramSharp.Hashtags.Models.Request;

/// <summary>
/// Represents the parameters required to search for a hashtag.
/// </summary>
public class HashtagSearchRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account performing the search.
    /// </summary>
    public string UserId { get; set; } = default!;

    /// <summary>
    /// The hashtag name to search for (without the leading #).
    /// </summary>
    public string Query { get; set; } = default!;
}
