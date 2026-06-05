using Newtonsoft.Json;

namespace InstagramSharp.Mentions.Models.Response;

public class MentionedComment
{
    [JsonProperty("mentioned_comment")]
    public MentionedCommentResult? MentionedCommentProp { get; set; }
}
