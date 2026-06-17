using RestSharp;
using InstagramSharp.BusinessDiscovery.Models.Request;
using InstagramSharp.BusinessDiscovery.Models.Response;

namespace InstagramSharp.BusinessDiscovery;

public class TBusinessDiscovery : IBusinessDiscovery
{
    private readonly IRestClient _client;

    public TBusinessDiscovery(IRestClient client) => _client = client;

    public RestResponse<BusinessDiscoveryResponse> Get(BusinessDiscoveryRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        // The fields parameter for business discovery uses a nested syntax: business_discovery.username(USERID){FIELDS}
        var fields = $"business_discovery.username({requestModel.Username}){{{requestModel.Fields}}}";
        request.AddQueryParameter("fields", fields);
        return _client.Execute<BusinessDiscoveryResponse>(request);
    }
}