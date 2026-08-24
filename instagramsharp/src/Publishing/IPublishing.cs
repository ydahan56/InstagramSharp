using InstagramSharp.Publishing.Models.Request;
using InstagramSharp.Publishing.Models.Response;
using RestSharp;

namespace InstagramSharp.Publishing;

/// <summary>
/// Provides operations for creating, publishing, and checking the status of media containers.
/// </summary>
public interface IPublishing
{
    /// <summary>
    /// Creates a media container for later publishing.
    /// </summary>
    /// <param name="requestModel">The request containing the media details to create the container from.</param>
    /// <returns>The REST response containing the created container's ID.</returns>
    RestResponse<ContainerCreateResponse> Create(ContainerCreateRequest requestModel);

    /// <summary>
    /// Publishes a previously created media container.
    /// </summary>
    /// <param name="requestModel">The request specifying the container to publish.</param>
    /// <returns>The REST response containing the published media's ID.</returns>
    RestResponse<PublishResponse> Publish(PublishRequest requestModel);

    /// <summary>
    /// Retrieves the status of a media container.
    /// </summary>
    /// <param name="requestModel">The request specifying the container ID and fields to retrieve.</param>
    /// <returns>The REST response containing the container status.</returns>
    RestResponse<ContainerStatusResponse> Get(ContainerStatusRequest requestModel);
}