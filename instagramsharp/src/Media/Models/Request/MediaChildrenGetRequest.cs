namespace InstagramSharp.Media.Models.Request;

public class MediaChildrenGetRequest
{
    public string MediaId { get; set; } = default!;
    public string? Fields { get; set; } = "id,media_type,media_url,permalink";
}