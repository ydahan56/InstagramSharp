namespace InstagramSharp.Hashtags.Models.Request;

/// <summary>
/// Represents the parameters required to retrieve recently searched hashtags for a user.
/// </summary>
public class RecentHashtagsRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account performing the query.
    /// </summary>
    public string UserId { get; set; } = default!;
}