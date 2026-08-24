using RestSharp;
using InstagramSharp.BusinessDiscovery.Models.Request;
using InstagramSharp.BusinessDiscovery.Models.Response;

namespace InstagramSharp.BusinessDiscovery;

/// <summary>
/// Default implementation of <see cref="IBusinessDiscovery"/> that queries the Instagram Graph API.
/// </summary>
public class TBusinessDiscovery : IBusinessDiscovery
{
    private readonly IRestClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="TBusinessDiscovery"/> class.
    /// </summary>
    /// <param name="client">The REST client used to execute requests against the Instagram Graph API.</param>
    public TBusinessDiscovery(IRestClient client) => _client = client;

    /// <inheritdoc />
    public RestResponse<BusinessDiscoveryResponse> Get(BusinessDiscoveryRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        // The fields parameter for business discovery uses a nested syntax: business_discovery.username(USERID){FIELDS}
        var fields = $"business_discovery.username({requestModel.Username}){{{requestModel.Fields}}}";
        request.AddQueryParameter("fields", fields);
        return _client.Execute<BusinessDiscoveryResponse>(request);
    }
}