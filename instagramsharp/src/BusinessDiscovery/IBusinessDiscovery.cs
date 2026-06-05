using RestSharp;
using InstagramSharp.BusinessDiscovery.Models.Request;
using InstagramSharp.BusinessDiscovery.Models.Response;

namespace InstagramSharp.BusinessDiscovery;

public interface IBusinessDiscovery
{
    RestResponse<BusinessDiscoveryResponse> Get(BusinessDiscoveryGetRequest requestModel);
}