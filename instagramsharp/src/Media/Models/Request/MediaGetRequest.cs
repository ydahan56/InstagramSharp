namespace InstagramSharp.Media.Models.Request;

public class MediaGetRequest
{
    public string MediaId { get; set; } = default!;
    public string? Fields { get; set; } = "id,caption,media_type,media_url,permalink,timestamp,username";
}
