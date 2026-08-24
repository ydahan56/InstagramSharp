using RestSharp;
using InstagramSharp.Stories.Models.Request;
using InstagramSharp.Stories.Models.Response;

namespace InstagramSharp.Stories;

/// <summary>
/// Default implementation of <see cref="IStories"/> that retrieves stories via the Instagram Graph API.
/// </summary>
public class TStories : IStories
{
    private readonly IRestClient _instagramApi;

    /// <summary>
    /// Initializes a new instance of the <see cref="TStories"/> class.
    /// </summary>
    /// <param name="instagramApi">The REST client used to execute requests against the Instagram Graph API.</param>
    public TStories(IRestClient instagramApi) => _instagramApi = instagramApi;

    /// <inheritdoc />
    public RestResponse<StoriesData> Get(StoriesGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/stories", Method.Get);

        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);

        return _instagramApi.Execute<StoriesData>(request);
    }
}