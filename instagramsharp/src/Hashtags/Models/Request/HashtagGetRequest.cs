namespace InstagramSharp.Hashtags.Models.Request;

public class HashtagGetRequest
{
    public string HashtagId { get; set; } = default!;
    public string? Fields { get; set; } = "id,name,media_count";
}
