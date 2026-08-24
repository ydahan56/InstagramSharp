using RestSharp;
using InstagramSharp.Insights.Models.Request;
using InstagramSharp.Insights.Models.Response;

namespace InstagramSharp.Insights;

/// <summary>
/// Default implementation of <see cref="IInsights"/> that retrieves insights via the Instagram Graph API.
/// </summary>
public class TInsights : IInsights
{
    private readonly IRestClient _instagramApi;

    /// <summary>
    /// Initializes a new instance of the <see cref="TInsights"/> class.
    /// </summary>
    /// <param name="instagramApi">The REST client used to execute requests against the Instagram Graph API.</param>
    public TInsights(IRestClient instagramApi) => _instagramApi = instagramApi;

    /// <inheritdoc />
    public RestResponse<MediaInsights> GetMedia(MediaInsightsGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.MediaId}/insights", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Metric)) request.AddQueryParameter("metric", requestModel.Metric);
        if (!string.IsNullOrWhiteSpace(requestModel.Period)) request.AddQueryParameter("period", requestModel.Period);
        return _instagramApi.Execute<MediaInsights>(request);
    }

    /// <inheritdoc />
    public RestResponse<AccountInsights> GetAccount(AccountInsightsGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/insights", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Metric)) request.AddQueryParameter("metric", requestModel.Metric);
        if (!string.IsNullOrWhiteSpace(requestModel.Period)) request.AddQueryParameter("period", requestModel.Period);
        return _instagramApi.Execute<AccountInsights>(request);
    }
}