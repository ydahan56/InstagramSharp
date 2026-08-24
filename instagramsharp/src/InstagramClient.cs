using RestSharp;
using InstagramSharp.Users;
using InstagramSharp.Media;
using InstagramSharp.Comments;
using InstagramSharp.Insights;
using InstagramSharp.Hashtags;
using InstagramSharp.Stories;
using InstagramSharp.Publishing;
using InstagramSharp.Mentions;
using InstagramSharp.Messaging;
using InstagramSharp.BusinessDiscovery;
using InstagramSharp.Authentication;

namespace InstagramSharp;

/// <summary>
/// Default implementation of <see cref="IInstagramClient"/>, providing access to all Instagram Graph API feature areas.
/// </summary>
public class InstagramClient : IInstagramClient
{
    /// <inheritdoc />
    public IUsers Users { get; }
    /// <inheritdoc />
    public IMedia Media { get; }
    /// <inheritdoc />
    public IComments Comments { get; }
    /// <inheritdoc />
    public IInsights Insights { get; }
    /// <inheritdoc />
    public IHashtags Hashtags { get; }
    /// <inheritdoc />
    public IStories Stories { get; }
    /// <inheritdoc />
    public IPublishing Publishing { get; }
    /// <inheritdoc />
    public IMentions Mentions { get; }
    /// <inheritdoc />
    public IBusinessDiscovery BusinessDiscovery { get; }
    /// <inheritdoc />
    public IMessaging Messaging { get; }

    private readonly IRestClient _client;
    private readonly string _accessToken;

    /// <summary>
    /// Initializes a new instance of the <see cref="InstagramClient"/> class.
    /// </summary>
    /// <param name="accessToken">The access token used to authenticate requests to the Instagram Graph API.</param>
    public InstagramClient(string accessToken)
    {
        _accessToken = accessToken;
        _client = CreateRestClient(accessToken);

        Users = new TUsers(_client);
        Media = new TMedia(_client);
        Comments = new TComments(_client);
        Insights = new TInsights(_client);
        Hashtags = new THashtags(_client);
        Stories = new TStories(_client);
        Publishing = new TPublishing(_client);
        Mentions = new TMentions(_client);
        BusinessDiscovery = new TBusinessDiscovery(_client);
        Messaging = new TMessaging(_client);
    }

    private static IRestClient CreateRestClient(string accessToken)
    {
        var options = new RestClientOptions
        {
            BaseUrl = new Uri("https://graph.facebook.com/v23.0")
        };

        var client = new RestClient(options);
        client.AddDefaultParameter("access_token", accessToken, ParameterType.QueryString);
        return client;
    }

    /// <inheritdoc />
    public InstagramOAuth CreateInstagramOAuth(string appId, string appSecret, string redirectUri)
        => new InstagramOAuth(appId, appSecret, redirectUri);
}