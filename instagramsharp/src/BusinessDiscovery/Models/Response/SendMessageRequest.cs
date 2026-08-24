using Newtonsoft.Json;

namespace InstagramSharp.Messaging.Models.Request;

/// <summary>
/// Represents a request to send a message to an Instagram user.
/// </summary>
public class SendMessageRequest
{
    /// <summary>
    /// The ID of the Instagram Professional Account sending the message. Not serialized in the request body.
    /// </summary>
    [JsonIgnore]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// The recipient of the message.
    /// </summary>
    [JsonProperty("recipient")]
    public MessageRecipient Recipient { get; set; } = new();

    /// <summary>
    /// The message content to send.
    /// </summary>
    [JsonProperty("message")]
    public MessagePayload Message { get; set; } = new();
}

/// <summary>
/// Identifies the recipient of a message.
/// </summary>
public class MessageRecipient
{
    /// <summary>
    /// The ID of the message recipient.
    /// </summary>
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
}

/// <summary>
/// Represents the content of a message.
/// </summary>
public class MessagePayload
{
    /// <summary>
    /// The text content of the message.
    /// </summary>
    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;

    // Additional properties like attachments can be added here
}