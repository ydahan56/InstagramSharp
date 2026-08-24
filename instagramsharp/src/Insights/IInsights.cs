using RestSharp;
using InstagramSharp.Insights.Models.Request;
using InstagramSharp.Insights.Models.Response;

namespace InstagramSharp.Insights;

/// <summary>
/// Provides operations for retrieving media and account performance insights.
/// </summary>
public interface IInsights
{
    /// <summary>
    /// Retrieves insight metrics for a specific media item.
    /// </summary>
    /// <param name="requestModel">The request specifying the media, metrics, and period.</param>
    /// <returns>The REST response containing the media insights.</returns>
    RestResponse<MediaInsights> GetMedia(MediaInsightsGetRequest requestModel);

    /// <summary>
    /// Retrieves insight metrics for an Instagram Professional Account.
    /// </summary>
    /// <param name="requestModel">The request specifying the account, metrics, and period.</param>
    /// <returns>The REST response containing the account insights.</returns>
    RestResponse<AccountInsights> GetAccount(AccountInsightsGetRequest requestModel);
}