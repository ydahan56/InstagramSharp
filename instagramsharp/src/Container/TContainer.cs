using RestSharp;
using InstagramSharp.Containers.Models.Request;
using InstagramSharp.Containers.Models.Response;

namespace InstagramSharp.Containers
{
    /// <summary>
    /// Default implementation of <see cref="IContainers"/> that retrieves container status via the Instagram Graph API.
    /// </summary>
    public class TContainers : IContainers
    {
        private readonly IRestClient _instagramApi;

        /// <summary>
        /// Initializes a new instance of the <see cref="TContainers"/> class.
        /// </summary>
        /// <param name="instagramApi">The REST client used to execute requests against the Instagram Graph API.</param>
        public TContainers(IRestClient instagramApi)
        {
            _instagramApi = instagramApi;
        }

        /// <inheritdoc />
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