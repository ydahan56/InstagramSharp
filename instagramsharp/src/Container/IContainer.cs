using RestSharp;
using InstagramSharp.Containers.Models.Request;
using InstagramSharp.Containers.Models.Response;

namespace InstagramSharp.Containers
{
    /// <summary>
    /// Provides operations for retrieving media container status information.
    /// </summary>
    public interface IContainers
    {
        /// <summary>
        /// Retrieves the status of a media container.
        /// </summary>
        /// <param name="requestModel">The request specifying the container ID and fields to retrieve.</param>
        /// <returns>The REST response containing the container status.</returns>
        RestResponse<Container> Get(ContainerGetRequest requestModel);
    }
}