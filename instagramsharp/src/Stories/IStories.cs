using RestSharp;
using InstagramSharp.Stories.Models.Request;
using InstagramSharp.Stories.Models.Response;

namespace InstagramSharp.Stories;

/// <summary>
/// Provides operations for retrieving a user's active Instagram stories.
/// </summary>
public interface IStories
{
    /// <summary>
    /// Retrieves the active stories for a user.
    /// </summary>
    /// <param name="requestModel">The request specifying the user and fields to retrieve.</param>
    /// <returns>The REST response containing the collection of stories.</returns>
    RestResponse<StoriesData> Get(StoriesGetRequest requestModel);
}