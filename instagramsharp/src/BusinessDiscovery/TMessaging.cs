using RestSharp;
using InstagramSharp.Messaging.Models.Request;
using InstagramSharp.Messaging.Models.Response;

namespace InstagramSharp.Messaging;

/// <summary>
/// Default implementation of <see cref="IMessaging"/> that sends messages via the Instagram Graph API.
/// </summary>
public class TMessaging : IMessaging
{
    private readonly IRestClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="TMessaging"/> class.
    /// </summary>
    /// <param name="client">The REST client used to execute requests against the Instagram Graph API.</param>
    public TMessaging(IRestClient client) => _client = client;

    /// <inheritdoc />
    public RestResponse<SendMessageResponse> SendMessage(SendMessageRequest requestModel)
    {
        // Instagram Messaging (Messenger Platform) typically uses POST /{ig-user-id}/messages
        var request = new RestRequest($"/{requestModel.UserId}/messages", Method.Post);
        request.AddJsonBody(requestModel);
        return _client.Execute<SendMessageResponse>(request);
    }
}