using RestSharp;
using InstagramSharp.Messaging.Models.Request;
using InstagramSharp.Messaging.Models.Response;

namespace InstagramSharp.Messaging;

public interface IMessaging
{
    RestResponse<SendMessageResponse> SendMessage(SendMessageRequest requestModel);
}