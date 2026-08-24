using RestSharp;
using InstagramSharp.Publishing.Models.Request;
using InstagramSharp.Publishing.Models.Response;

namespace InstagramSharp.Publishing;

/// <summary>
/// Default implementation of <see cref="IPublishing"/> that manages media publishing via the Instagram Graph API.
/// </summary>
public class TPublishing : IPublishing
{
    private readonly IRestClient _instagramApi;

    /// <summary>
    /// Initializes a new instance of the <see cref="TPublishing"/> class.
    /// </summary>
    /// <param name="instagramApi">The REST client used to execute requests against the Instagram Graph API.</param>
    public TPublishing(IRestClient instagramApi)
    {
        _instagramApi = instagramApi;
    }

    /// <inheritdoc />
    public RestResponse<ContainerCreateResponse> Create(ContainerCreateRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/media", Method.Post);

        if (!string.IsNullOrWhiteSpace(requestModel.ImageUrl))
        {
            request.AddParameter("image_url", requestModel.ImageUrl);
        }

        if (!string.IsNullOrWhiteSpace(requestModel.VideoUrl))
        {
            request.AddParameter("video_url", requestModel.VideoUrl);
        }

        if (!string.IsNullOrWhiteSpace(requestModel.Caption))
        {
            request.AddParameter("caption", requestModel.Caption);
        }

        if (!string.IsNullOrWhiteSpace(requestModel.MediaType))
        {
            request.AddParameter("media_type", requestModel.MediaType);
        }

        if (!string.IsNullOrWhiteSpace(requestModel.Children))
        {
            request.AddParameter("children", requestModel.Children);
        }

        if (!string.IsNullOrWhiteSpace(requestModel.IsCarouselItem))
        {
            request.AddParameter("is_carousel_item", requestModel.IsCarouselItem);
        }

        return _instagramApi.Execute<ContainerCreateResponse>(request);
    }

    /// <inheritdoc />
    public RestResponse<PublishResponse> Publish(PublishRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/media_publish", Method.Post);
        request.AddParameter("creation_id", requestModel.CreationId);
        return _instagramApi.Execute<PublishResponse>(request);
    }

    /// <inheritdoc />
    public RestResponse<ContainerStatusResponse> Get(ContainerStatusRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.ContainerId}", Method.Get);

        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
        {
            request.AddQueryParameter("fields", requestModel.Fields);
        }

        return _instagramApi.Execute<ContainerStatusResponse>(request);
    }
}