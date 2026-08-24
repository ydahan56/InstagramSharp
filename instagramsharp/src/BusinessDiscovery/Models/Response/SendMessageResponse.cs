using Newtonsoft.Json;

namespace InstagramSharp.Messaging.Models.Response;

/// <summary>
/// Represents the response returned after successfully sending a message.
/// </summary>
public class SendMessageResponse
{
    /// <summary>
    /// The ID of the message recipient.
    /// </summary>
    [JsonProperty("recipient_id")]
    public string RecipientId { get; set; } = string.Empty;

    /// <summary>
    /// The ID of the sent message.
    /// </summary>
    [JsonProperty("message_id")]
    public string MessageId { get; set; } = string.Empty;
}