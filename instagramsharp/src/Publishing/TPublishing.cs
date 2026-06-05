using RestSharp;
using InstagramSharp.Publishing.Models.Request;
using InstagramSharp.Publishing.Models.Response;

namespace InstagramSharp.Publishing;

public class TPublishing : IPublishing
{
    private readonly IRestClient _instagramApi;

    public TPublishing(IRestClient instagramApi)
    {
        _instagramApi = instagramApi;
    }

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

    public RestResponse<PublishResponse> Publish(PublishRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/media_publish", Method.Post);
        request.AddParameter("creation_id", requestModel.CreationId);
        return _instagramApi.Execute<PublishResponse>(request);
    }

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