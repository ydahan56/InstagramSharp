using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class UserMentionedComment
{
    [JsonProperty("mentioned_comment")]
    public MentionedCommentResult? MentionedComment { get; set; }
}
