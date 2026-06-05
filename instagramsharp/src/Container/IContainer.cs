using RestSharp;
using InstagramSharp.Containers.Models.Request;
using InstagramSharp.Containers.Models.Response;

namespace InstagramSharp.Containers
{
    public interface IContainers
    {
        RestResponse<Container> Get(ContainerGetRequest requestModel);
    }
}