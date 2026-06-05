namespace InstagramSharp.Users.Models.Request;

public class UserMentionedMediaGetRequest
{
    public string UserId { get; set; } = default!;
    public string MediaId { get; set; } = default!;
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}