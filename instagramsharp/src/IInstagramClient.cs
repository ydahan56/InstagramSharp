using InstagramSharp.Users;
using InstagramSharp.Media;
using InstagramSharp.Comments;
using InstagramSharp.Insights;
using InstagramSharp.Stories;
using InstagramSharp.Hashtags;
using InstagramSharp.Mentions;
using InstagramSharp.BusinessDiscovery;
using InstagramSharp.Messaging;
using InstagramSharp.Publishing;
using InstagramSharp.Authentication;

public interface IInstagramClient
{
    IUsers Users { get; }

    IMedia Media { get; }

    IComments Comments { get; }

    IInsights Insights { get; }

    IStories Stories { get; }

    IHashtags Hashtags { get; }

    IPublishing Publishing { get; }

    IMentions Mentions { get; }

    IBusinessDiscovery BusinessDiscovery { get; }

    IMessaging Messaging { get; }

    InstagramOAuth CreateInstagramOAuth(string appId, string appSecret, string redirectUri);
}