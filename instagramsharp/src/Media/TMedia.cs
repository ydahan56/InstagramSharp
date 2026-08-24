using RestSharp;
using InstagramSharp.Media.Models.Request;
using InstagramSharp.Media.Models.Response;

namespace InstagramSharp.Media;

/// <summary>
/// Default implementation of <see cref="IMedia"/> that retrieves media via the Instagram Graph API.
/// </summary>
public class TMedia : IMedia
{
    private readonly IRestClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="TMedia"/> class.
    /// </summary>
    /// <param name="client">The REST client used to execute requests against the Instagram Graph API.</param>
    public TMedia(IRestClient client) => _client = client;

    /// <inheritdoc />
    public RestResponse<MediaResponse> Get(MediaGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.MediaId}", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);
        return _client.Execute<MediaResponse>(request);
    }

    /// <inheritdoc />
    public RestResponse<MediaListResponse> List(MediaListRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/media", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);
        return _client.Execute<MediaListResponse>(request);
    }
}