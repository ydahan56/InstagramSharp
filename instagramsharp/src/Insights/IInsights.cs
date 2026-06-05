using RestSharp;
using InstagramSharp.Insights.Models.Request;
using InstagramSharp.Insights.Models.Response;

namespace InstagramSharp.Insights;

public interface IInsights
{
    RestResponse<MediaInsights> GetMedia(MediaInsightsGetRequest requestModel);
    RestResponse<AccountInsights> GetAccount(AccountInsightsGetRequest requestModel);
}