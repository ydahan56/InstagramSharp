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

public class InstagramClient : IInstagramClient
{
    public IUsers Users { get; }
    public IMedia Media { get; }
    public IComments Comments { get; }
    public IInsights Insights { get; }
    public IHashtags Hashtags { get; }
    public IStories Stories { get; }
    public IPublishing Publishing { get; }
    public IMentions Mentions { get; }
    public IBusinessDiscovery BusinessDiscovery { get; }
    public IMessaging Messaging { get; }

    private readonly IRestClient _client;
    private readonly string _accessToken;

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

    public InstagramOAuth CreateInstagramOAuth(string appId, string appSecret, string redirectUri)
        => new InstagramOAuth(appId, appSecret, redirectUri);
}