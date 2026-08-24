using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

/// <summary>
/// Represents the response returned from a hashtag search query.
/// </summary>
public class HashtagSearchResponse
{
    /// <summary>
    /// The list of hashtags matching the search query.
    /// </summary>
    [JsonProperty("data")]
    public List<Hashtag> Data { get; set; } = [];
}
