using Newtonsoft.Json;

namespace InstagramSharp.Messaging.Models.Request;

public class SendMessageRequest
{
    [JsonIgnore]
    public string UserId { get; set; } = string.Empty;

    [JsonProperty("recipient")]
    public MessageRecipient Recipient { get; set; } = new();

    [JsonProperty("message")]
    public MessagePayload Message { get; set; } = new();
}

public class MessageRecipient
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;
}

public class MessagePayload
{
    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;
    
    // Additional properties like attachments can be added here
}