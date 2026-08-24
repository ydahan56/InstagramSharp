using Newtonsoft.Json;

namespace InstagramSharp.Hashtags.Models.Response;

/// <summary>
/// Represents the response returned when retrieving recently searched hashtags.
/// </summary>
public class RecentHashtagsResponse
{
    /// <summary>
    /// The list of recently searched hashtags.
    /// </summary>
    [JsonProperty("data")]
    public List<Hashtag> Data { get; set; } = [];
}
