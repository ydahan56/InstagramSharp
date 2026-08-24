using RestSharp;
using InstagramSharp.BusinessDiscovery.Models.Request;
using InstagramSharp.BusinessDiscovery.Models.Response;

namespace InstagramSharp.BusinessDiscovery;

/// <summary>
/// Provides access to the Instagram Business Discovery API, allowing lookup of public data for other Instagram Professional accounts.
/// </summary>
public interface IBusinessDiscovery
{
    /// <summary>
    /// Retrieves business discovery information for the account specified in the request.
    /// </summary>
    /// <param name="requestModel">The request containing the querying user ID, target username, and fields to retrieve.</param>
    /// <returns>The REST response containing the business discovery data.</returns>
    RestResponse<BusinessDiscoveryResponse> Get(BusinessDiscoveryRequest requestModel);
}