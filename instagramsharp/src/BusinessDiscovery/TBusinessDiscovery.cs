using RestSharp;
using InstagramSharp.BusinessDiscovery.Models.Request;
using InstagramSharp.BusinessDiscovery.Models.Response;

namespace InstagramSharp.BusinessDiscovery;

public class TBusinessDiscovery : IBusinessDiscovery
{
    private readonly IRestClient _instagramApi;

    public TBusinessDiscovery(IRestClient instagramApi) => _instagramApi = instagramApi;

    public RestResponse<BusinessDiscoveryResponse> Get(BusinessDiscoveryGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        request.AddQueryParameter("fields", $"business_discovery.username({requestModel.Username}){{{requestModel.Fields}}}");
        return _instagramApi.Execute<BusinessDiscoveryResponse>(request);
    }
}