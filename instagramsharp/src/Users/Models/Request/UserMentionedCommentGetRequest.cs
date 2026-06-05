namespace InstagramSharp.Users.Models.Request;

public class UserMentionedCommentGetRequest
{
    public string UserId { get; set; } = default!;
    public string CommentId { get; set; } = default!;
    public string? Fields { get; set; } = "id,text,timestamp,username";
}
