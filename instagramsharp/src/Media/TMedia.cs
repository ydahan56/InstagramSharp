using RestSharp;
using InstagramSharp.Media.Models.Request;
using InstagramSharp.Media.Models.Response;

namespace InstagramSharp.Media;

public class TMedia : IMedia
{
    private readonly IRestClient _client;

    public TMedia(IRestClient client) => _client = client;

    public RestResponse<MediaResponse> Get(MediaGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.MediaId}", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);
        return _client.Execute<MediaResponse>(request);
    }

    public RestResponse<MediaListResponse> List(MediaListRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/media", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);
        return _client.Execute<MediaListResponse>(request);
    }
}