using RestSharp;
using InstagramSharp.Messaging.Models.Request;
using InstagramSharp.Messaging.Models.Response;

namespace InstagramSharp.Messaging;

/// <summary>
/// Provides access to the Instagram Messaging API for sending messages to users.
/// </summary>
public interface IMessaging
{
    /// <summary>
    /// Sends a message to a recipient on behalf of the specified Instagram user.
    /// </summary>
    /// <param name="requestModel">The request containing the sender user ID, recipient, and message payload.</param>
    /// <returns>The REST response containing the sent message result.</returns>
    RestResponse<SendMessageResponse> SendMessage(SendMessageRequest requestModel);
}