using RestSharp;
using InstagramSharp.Hashtags.Models.Request;
using InstagramSharp.Hashtags.Models.Response;

namespace InstagramSharp.Hashtags;

public class THashtags : IHashtags
{
    private readonly IRestClient _instagramApi;

    public THashtags(IRestClient instagramApi) => _instagramApi = instagramApi;

    public RestResponse<HashtagSearchResponse> Search(HashtagSearchRequest requestModel)
    {
        var request = new RestRequest("/ig_hashtag_search", Method.Get);
        request.AddQueryParameter("user_id", requestModel.UserId);
        request.AddQueryParameter("q", requestModel.Query);
        return _instagramApi.Execute<HashtagSearchResponse>(request);
    }

    public RestResponse<Hashtag> Get(HashtagGetRequest requestModel)
        => _instagramApi.Execute<Hashtag>(new RestRequest($"/{requestModel.HashtagId}", Method.Get));

    public RestResponse<HashtagMedia> GetTopMedia(HashtagMediaRequest requestModel)
        => ExecuteMedia($"/{requestModel.HashtagId}/top_media", requestModel);

    public RestResponse<HashtagMedia> GetRecentMedia(HashtagMediaRequest requestModel)
        => ExecuteMedia($"/{requestModel.HashtagId}/recent_media", requestModel);

    public RestResponse<RecentHashtagsResponse> GetRecentlySearched(RecentHashtagsRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/recently_searched_hashtags", Method.Get);
        return _instagramApi.Execute<RecentHashtagsResponse>(request);
    }

    private RestResponse<HashtagMedia> ExecuteMedia(string resource, HashtagMediaRequest requestModel)
    {
        var request = new RestRequest(resource, Method.Get);
        request.AddQueryParameter("user_id", requestModel.UserId);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields)) request.AddQueryParameter("fields", requestModel.Fields);
        return _instagramApi.Execute<HashtagMedia>(request);
    }
}