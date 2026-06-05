using RestSharp;
using InstagramSharp.Containers.Models.Request;
using InstagramSharp.Containers.Models.Response;

namespace InstagramSharp.Containers
{
    public class TContainers : IContainers
    {
        private readonly IRestClient _instagramApi;

        public TContainers(IRestClient instagramApi)
        {
            _instagramApi = instagramApi;
        }

        public RestResponse<Container> Get(
            ContainerGetRequest requestModel)
        {
            var request = new RestRequest(
                $"/{requestModel.ContainerId}",
                Method.Get);

            if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            {
                request.AddQueryParameter(
                    "fields",
                    requestModel.Fields);
            }

            return _instagramApi.Execute<Container>(request);
        }
    }
}