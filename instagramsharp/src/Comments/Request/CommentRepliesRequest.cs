namespace InstagramSharp.Comments.Models.Request;

public class CommentRepliesRequest
{
    public string CommentId { get; set; } = default!;
    public string? Fields { get; set; } = "id,text,timestamp,username";
    public int? Limit { get; set; }
    public string? After { get; set; }
    public string? Before { get; set; }
}
