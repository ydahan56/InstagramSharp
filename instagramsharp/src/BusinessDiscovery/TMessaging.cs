using RestSharp;
using InstagramSharp.Messaging.Models.Request;
using InstagramSharp.Messaging.Models.Response;

namespace InstagramSharp.Messaging;

public class TMessaging : IMessaging
{
    private readonly IRestClient _client;

    public TMessaging(IRestClient client) => _client = client;

    public RestResponse<SendMessageResponse> SendMessage(SendMessageRequest requestModel)
    {
        // Instagram Messaging (Messenger Platform) typically uses POST /{ig-user-id}/messages
        var request = new RestRequest($"/{requestModel.UserId}/messages", Method.Post);
        request.AddJsonBody(requestModel);
        return _client.Execute<SendMessageResponse>(request);
    }
}