using System.Text.Json;
using RestSharp;

namespace InstagramSharp.Authentication;

/// <summary>
/// Handles the Instagram OAuth authorization flow, including building authorization URLs,
/// exchanging authorization codes for access tokens, and refreshing long-lived tokens.
/// </summary>
public class InstagramOAuth
{
    private readonly string _appId;
    private readonly string _appSecret;
    private readonly string _redirectUri;

    private readonly IRestClient _apiClient;
    private readonly IRestClient _graphClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="InstagramOAuth"/> class.
    /// </summary>
    /// <param name="appId">The Instagram app's client ID.</param>
    /// <param name="appSecret">The Instagram app's client secret.</param>
    /// <param name="redirectUri">The redirect URI registered with the Instagram app.</param>
    public InstagramOAuth(string appId, string appSecret, string redirectUri)
    {
        _appId = appId;
        _appSecret = appSecret;
        _redirectUri = redirectUri;

        // api.instagram.com for OAuth authorization and token exchange
        _apiClient = new RestClient(new RestClientOptions("https://api.instagram.com")
        {
            Timeout = TimeSpan.FromSeconds(120000)
        });

        // graph.instagram.com for token exchange and refresh
        _graphClient = new RestClient(new RestClientOptions("https://graph.instagram.com")
        {
            Timeout = TimeSpan.FromSeconds(120000)
        });
    }

    /// <summary>
    /// Builds the Instagram authorization URL that the user should be redirected to in order to grant permissions.
    /// </summary>
    /// <param name="scope">The comma-separated list of permission scopes to request.</param>
    /// <param name="state">An optional opaque value used to maintain state between the request and callback.</param>
    /// <returns>The fully constructed authorization URL.</returns>
    public string BuildAuthorizationUrl(string scope = "user_profile,user_media,user_insights", string? state = null)
    {
        var baseUrl = "https://api.instagram.com/oauth/authorize";

        var parameters = new Dictionary<string, string>
        {
            ["client_id"] = _appId,
            ["redirect_uri"] = _redirectUri,
            ["response_type"] = "code",
            ["scope"] = scope
        };

        if (!string.IsNullOrWhiteSpace(state))
            parameters["state"] = state;

        var queryString = string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));

        return $"{baseUrl}?{queryString}";
    }

    /// <summary>
    /// Exchanges an authorization code for a short-lived access token.
    /// </summary>
    /// <param name="code">The authorization code received from the OAuth redirect.</param>
    /// <param name="ct">A token to cancel the asynchronous operation.</param>
    /// <returns>The authentication response containing the access token and user ID.</returns>
    /// <exception cref="AuthException">Thrown when the token exchange fails or no data is returned.</exception>
    public async Task<InstagramAuthResponse> ExchangeCodeForTokenAsync(string code, CancellationToken ct = default)
    {
        var request = new RestRequest("/oauth/access_token", Method.Post);
        request.AddParameter("client_id", _appId);
        request.AddParameter("client_secret", _appSecret);
        request.AddParameter("redirect_uri", _redirectUri);
        request.AddParameter("code", code);
        request.AddParameter("grant_type", "authorization_code");

        var response = await _apiClient.ExecuteAsync<InstagramAuthResponse>(request, ct).ConfigureAwait(false);
        if (!response.IsSuccessful)
            throw new AuthException($"Failed to exchange code for token: {response.StatusDescription}", response.Content);

        return response.Data ?? throw new AuthException("No auth data returned", response.Content);
    }

    /// <summary>
    /// Exchanges a short-lived access token for a long-lived access token.
    /// </summary>
    /// <param name="shortLivedToken">The short-lived access token to exchange.</param>
    /// <param name="ct">A token to cancel the asynchronous operation.</param>
    /// <returns>The response containing the long-lived access token.</returns>
    /// <exception cref="AuthException">Thrown when the token exchange fails or no data is returned.</exception>
    public async Task<InstagramLongLivedTokenResponse> ExchangeShortLivedForLongLivedTokenAsync(
        string shortLivedToken,
        CancellationToken ct = default)
    {
        // GET https://graph.instagram.com/access_token?grant_type=ig_exchange_token&client_secret=...&access_token=...
        var request = new RestRequest("/access_token", Method.Get);
        request.AddQueryParameter("grant_type", "ig_exchange_token");
        request.AddQueryParameter("client_secret", _appSecret);
        request.AddQueryParameter("access_token", shortLivedToken);

        var response = await _graphClient.ExecuteAsync<InstagramLongLivedTokenResponse>(request, ct).ConfigureAwait(false);
        if (!response.IsSuccessful)
            throw new AuthException($"Failed to exchange short-lived token for long-lived token: {response.StatusDescription}", response.Content);

        return response.Data ?? throw new AuthException("No long-lived token data returned", response.Content);
    }

    /// <summary>
    /// Refreshes a long-lived access token, extending its validity.
    /// </summary>
    /// <param name="longLivedToken">The long-lived access token to refresh.</param>
    /// <param name="ct">A token to cancel the asynchronous operation.</param>
    /// <returns>The response containing the refreshed long-lived access token.</returns>
    /// <exception cref="AuthException">Thrown when the refresh fails or no data is returned.</exception>
    public async Task<InstagramLongLivedTokenResponse> RefreshLongLivedTokenAsync(
        string longLivedToken,
        CancellationToken ct = default)
    {
        // GET https://graph.instagram.com/refresh_access_token?grant_type=ig_refresh_token&access_token=...
        var request = new RestRequest("/refresh_access_token", Method.Get);
        request.AddQueryParameter("grant_type", "ig_refresh_token");
        request.AddQueryParameter("access_token", longLivedToken);

        var response = await _graphClient.ExecuteAsync<InstagramLongLivedTokenResponse>(request, ct).ConfigureAwait(false);
        if (!response.IsSuccessful)
            throw new AuthException($"Failed to refresh long-lived token: {response.StatusDescription}", response.Content);

        return response.Data ?? throw new AuthException("No refreshed token data returned", response.Content);
    }

    /// <summary>
    /// Extracts the authorization code from a redirect URI returned by Instagram after user authorization.
    /// </summary>
    /// <param name="redirectUri">The full redirect URI containing the authorization code.</param>
    /// <returns>The extracted authorization code.</returns>
    /// <exception cref="AuthException">Thrown when no 'code' parameter is found in the redirect URI.</exception>
    public string ParseCodeFromRedirectUri(string redirectUri)
    {
        var uri = new Uri(redirectUri);
        var query = System.Web.HttpUtility.ParseQueryString(uri.Query);

        var code = query["code"];
        if (string.IsNullOrWhiteSpace(code))
            throw new AuthException("No 'code' parameter found in redirect URI");

        return code;
    }
}