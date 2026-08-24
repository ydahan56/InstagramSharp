namespace InstagramSharp.Hashtags.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve hashtag details.
/// </summary>
public class HashtagGetRequest
{
    /// <summary>
    /// The ID of the hashtag to retrieve.
    /// </summary>
    public string HashtagId { get; set; } = default!;

    /// <summary>
    /// The comma-separated list of fields to retrieve.
    /// </summary>
    public string? Fields { get; set; } = "id,name,media_count";
}
