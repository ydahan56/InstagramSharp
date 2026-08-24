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

/// <summary>
/// Defines the entry point for interacting with the Instagram Graph API, providing access to all supported feature areas.
/// </summary>
public interface IInstagramClient
{
    /// <summary>
    /// Gets the client for retrieving Instagram user profile information.
    /// </summary>
    IUsers Users { get; }

    /// <summary>
    /// Gets the client for retrieving Instagram media items.
    /// </summary>
    IMedia Media { get; }

    /// <summary>
    /// Gets the client for managing comments on media items.
    /// </summary>
    IComments Comments { get; }

    /// <summary>
    /// Gets the client for retrieving account and media insights.
    /// </summary>
    IInsights Insights { get; }

    /// <summary>
    /// Gets the client for retrieving a user's active stories.
    /// </summary>
    IStories Stories { get; }

    /// <summary>
    /// Gets the client for searching hashtags and retrieving hashtag media.
    /// </summary>
    IHashtags Hashtags { get; }

    /// <summary>
    /// Gets the client for creating and publishing media containers.
    /// </summary>
    IPublishing Publishing { get; }

    /// <summary>
    /// Gets the client for retrieving and replying to mentions.
    /// </summary>
    IMentions Mentions { get; }

    /// <summary>
    /// Gets the client for performing business discovery lookups.
    /// </summary>
    IBusinessDiscovery BusinessDiscovery { get; }

    /// <summary>
    /// Gets the client for sending messages via the Instagram Messaging API.
    /// </summary>
    IMessaging Messaging { get; }

    /// <summary>
    /// Creates a new <see cref="InstagramOAuth"/> instance for handling the OAuth authorization flow.
    /// </summary>
    /// <param name="appId">The Instagram app's client ID.</param>
    /// <param name="appSecret">The Instagram app's client secret.</param>
    /// <param name="redirectUri">The redirect URI registered with the Instagram app.</param>
    /// <returns>A new <see cref="InstagramOAuth"/> instance.</returns>
    InstagramOAuth CreateInstagramOAuth(string appId, string appSecret, string redirectUri);
}