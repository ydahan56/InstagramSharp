namespace InstagramSharp.Hashtags.Models.Request;

public class HashtagMediaRequest
{
    public string HashtagId { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp";
}
