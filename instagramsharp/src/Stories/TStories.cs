using RestSharp;
using InstagramSharp.Stories.Models.Request;
using InstagramSharp.Stories.Models.Response;

namespace InstagramSharp.Stories;

public class TStories : IStories
{
    private readonly IRestClient _instagramApi;

    public TStories(IRestClient instagramApi) => _instagramApi = instagramApi;

    public RestResponse<StoriesData> Get(StoriesGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/stories", Method.Get);

        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);

        return _instagramApi.Execute<StoriesData>(request);
    }
}