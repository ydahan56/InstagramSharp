using RestSharp;
using InstagramSharp.Media.Models.Request;
using InstagramSharp.Media.Models.Response;

namespace InstagramSharp.Media;

public class TMedia : IMedia
{
    private readonly IRestClient _instagramApi;

    public TMedia(IRestClient instagramApi)
    {
        _instagramApi = instagramApi;
    }

    public RestResponse<MediaData> Get(MediaGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.MediaId}", Method.Get);

        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
        {
            request.AddQueryParameter("fields", requestModel.Fields);
        }

        return _instagramApi.Execute<MediaData>(request);
    }

    public RestResponse<MediaData> GetChildren(MediaChildrenGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.MediaId}/children", Method.Get);

        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
        {
            request.AddQueryParameter("fields", requestModel.Fields);
        }

        return _instagramApi.Execute<MediaData>(request);
    }
}