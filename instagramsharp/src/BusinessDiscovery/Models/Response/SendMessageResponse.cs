using Newtonsoft.Json;

namespace InstagramSharp.Messaging.Models.Response;

public class SendMessageResponse
{
    [JsonProperty("recipient_id")]
    public string RecipientId { get; set; } = string.Empty;

    [JsonProperty("message_id")]
    public string MessageId { get; set; } = string.Empty;
}