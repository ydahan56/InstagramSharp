namespace InstagramSharp.Users.Models.Request;

public class UserStoriesGetRequest
{
    public string UserId { get; set; } = default!;
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}
