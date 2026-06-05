using InstagramSharp.Publishing.Models.Request;
using InstagramSharp.Publishing.Models.Response;
using RestSharp;

namespace InstagramSharp.Publishing;

public interface IPublishing
{
    RestResponse<ContainerCreateResponse> Create(ContainerCreateRequest requestModel);

    RestResponse<PublishResponse> Publish(PublishRequest requestModel);

    RestResponse<ContainerStatusResponse> Get(ContainerStatusRequest requestModel);
}