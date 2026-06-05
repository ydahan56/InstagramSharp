namespace InstagramSharp.Comments.Models.Request;

public class CommentCreateRequest
{
    public string MediaId { get; set; } = default!;
    public string Message { get; set; } = default!;
}
