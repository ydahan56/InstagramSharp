using RestSharp;
using InstagramSharp.Insights.Models.Request;
using InstagramSharp.Insights.Models.Response;

namespace InstagramSharp.Insights;

public class TInsights : IInsights
{
    private readonly IRestClient _instagramApi;

    public TInsights(IRestClient instagramApi) => _instagramApi = instagramApi;

    public RestResponse<MediaInsights> GetMedia(MediaInsightsGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.MediaId}/insights", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Metric)) request.AddQueryParameter("metric", requestModel.Metric);
        if (!string.IsNullOrWhiteSpace(requestModel.Period)) request.AddQueryParameter("period", requestModel.Period);
        return _instagramApi.Execute<MediaInsights>(request);
    }

    public RestResponse<AccountInsights> GetAccount(AccountInsightsGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/insights", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Metric)) request.AddQueryParameter("metric", requestModel.Metric);
        if (!string.IsNullOrWhiteSpace(requestModel.Period)) request.AddQueryParameter("period", requestModel.Period);
        return _instagramApi.Execute<AccountInsights>(request);
    }
}