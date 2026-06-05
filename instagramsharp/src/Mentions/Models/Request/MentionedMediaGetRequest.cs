namespace InstagramSharp.Mentions.Models.Request;

public class MentionedMediaGetRequest
{
    public string UserId { get; set; } = default!;
    public string MediaId { get; set; } = default!;
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}
