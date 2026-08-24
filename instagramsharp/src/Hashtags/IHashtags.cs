using RestSharp;
using InstagramSharp.Hashtags.Models.Request;
using InstagramSharp.Hashtags.Models.Response;

namespace InstagramSharp.Hashtags;

/// <summary>
/// Provides operations for searching hashtags and retrieving hashtag-related media.
/// </summary>
public interface IHashtags
{
    /// <summary>
    /// Searches for a hashtag ID by its name.
    /// </summary>
    /// <param name="requestModel">The request specifying the querying user and search query.</param>
    /// <returns>The REST response containing matching hashtags.</returns>
    RestResponse<HashtagSearchResponse> Search(HashtagSearchRequest requestModel);

    /// <summary>
    /// Retrieves details for a specific hashtag.
    /// </summary>
    /// <param name="requestModel">The request specifying the hashtag ID and fields to retrieve.</param>
    /// <returns>The REST response containing the hashtag details.</returns>
    RestResponse<Hashtag> Get(HashtagGetRequest requestModel);

    /// <summary>
    /// Retrieves the top-performing media tagged with a hashtag.
    /// </summary>
    /// <param name="requestModel">The request specifying the hashtag, querying user, and fields to retrieve.</param>
    /// <returns>The REST response containing the top media.</returns>
    RestResponse<HashtagMedia> GetTopMedia(HashtagMediaRequest requestModel);

    /// <summary>
    /// Retrieves the most recent media tagged with a hashtag.
    /// </summary>
    /// <param name="requestModel">The request specifying the hashtag, querying user, and fields to retrieve.</param>
    /// <returns>The REST response containing the recent media.</returns>
    RestResponse<HashtagMedia> GetRecentMedia(HashtagMediaRequest requestModel);

    /// <summary>
    /// Retrieves the hashtags recently searched for by a user.
    /// </summary>
    /// <param name="requestModel">The request specifying the querying user.</param>
    /// <returns>The REST response containing the recently searched hashtags.</returns>
    RestResponse<RecentHashtagsResponse> GetRecentlySearched(RecentHashtagsRequest requestModel);
}