using RestSharp;
using InstagramSharp.Media.Models.Request;
using InstagramSharp.Media.Models.Response;

namespace InstagramSharp.Media;

/// <summary>
/// Provides operations for retrieving Instagram media items.
/// </summary>
public interface IMedia
{
    /// <summary>
    /// Retrieves a single media item.
    /// </summary>
    /// <param name="requestModel">The request specifying the media ID and fields to retrieve.</param>
    /// <returns>The REST response containing the media item.</returns>
    RestResponse<MediaResponse> Get(MediaGetRequest requestModel);

    /// <summary>
    /// Lists media items for a given user.
    /// </summary>
    /// <param name="requestModel">The request specifying the user and fields to retrieve.</param>
    /// <returns>The REST response containing the collection of media items.</returns>
    RestResponse<MediaListResponse> List(MediaListRequest requestModel);
}