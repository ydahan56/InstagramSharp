namespace InstagramSharp.Stories.Models.Request;

public class StoriesGetRequest
{
    public string UserId { get; set; } = default!;
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}