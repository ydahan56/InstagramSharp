using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class UserMentionedMedia
{
    [JsonProperty("mentioned_media")]
    public MentionedMediaResult? MentionedMedia { get; set; }
}
