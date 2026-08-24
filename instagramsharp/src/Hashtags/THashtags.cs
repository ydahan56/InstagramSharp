using RestSharp;
using InstagramSharp.Hashtags.Models.Request;
using InstagramSharp.Hashtags.Models.Response;

namespace InstagramSharp.Hashtags;

/// <summary>
/// Default implementation of <see cref="IHashtags"/> that interacts with hashtags via the Instagram Graph API.
/// </summary>
public class THashtags : IHashtags
{
    private readonly IRestClient _instagramApi;

    /// <summary>
    /// Initializes a new instance of the <see cref="THashtags"/> class.
    /// </summary>
    /// <param name="instagramApi">The REST client used to execute requests against the Instagram Graph API.</param>
    public THashtags(IRestClient instagramApi) => _instagramApi = instagramApi;

    /// <inheritdoc />
    public RestResponse<HashtagSearchResponse> Search(HashtagSearchRequest requestModel)
    {
        var request = new RestRequest("/ig_hashtag_search", Method.Get);
        request.AddQueryParameter("user_id", requestModel.UserId);
        request.AddQueryParameter("q", requestModel.Query);
        return _instagramApi.Execute<HashtagSearchResponse>(request);
    }

    /// <inheritdoc />
    public RestResponse<Hashtag> Get(HashtagGetRequest requestModel)
        => _instagramApi.Execute<Hashtag>(new RestRequest($"/{requestModel.HashtagId}", Method.Get));

    /// <inheritdoc />
    public RestResponse<HashtagMedia> GetTopMedia(HashtagMediaRequest requestModel)
        => ExecuteMedia($"/{requestModel.HashtagId}/top_media", requestModel);

    /// <inheritdoc />
    public RestResponse<HashtagMedia> GetRecentMedia(HashtagMediaRequest requestModel)
        => ExecuteMedia($"/{requestModel.HashtagId}/recent_media", requestModel);

    /// <inheritdoc />
    public RestResponse<RecentHashtagsResponse> GetRecentlySearched(RecentHashtagsRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/recently_searched_hashtags", Method.Get);
        return _instagramApi.Execute<RecentHashtagsResponse>(request);
    }

    /// <summary>
    /// Executes a media request for a given hashtag resource endpoint.
    /// </summary>
    /// <param name="resource">The API resource path to request.</param>
    /// <param name="requestModel">The request containing the querying user and fields to retrieve.</param>
    /// <returns>The REST response containing the hashtag media.</returns>
    private RestResponse<HashtagMedia> ExecuteMedia(string resource, HashtagMediaRequest requestModel)
    {
        var request = new RestRequest(resource, Method.Get);
        request.AddQueryParameter("user_id", requestModel.UserId);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields)) request.AddQueryParameter("fields", requestModel.Fields);
        return _instagramApi.Execute<HashtagMedia>(request);
    }
}