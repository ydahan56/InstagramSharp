namespace InstagramSharp.Hashtags.Models.Request;

public class HashtagSearchRequest
{
    public string UserId { get; set; } = default!;
    public string Query { get; set; } = default!;
}
