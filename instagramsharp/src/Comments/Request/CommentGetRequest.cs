namespace InstagramSharp.Comments.Models.Request;

public class CommentGetRequest
{
    public string CommentId { get; set; } = default!;
    public string? Fields { get; set; } = "id,text,timestamp,username";
}
