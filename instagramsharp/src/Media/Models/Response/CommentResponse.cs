using Newtonsoft.Json;
using InstagramSharp.Media.Models.Response;

namespace InstagramSharp.Comments.Models.Response;

public class CommentResponse
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;

    [JsonProperty("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonProperty("username")]
    public string Username { get; set; } = string.Empty;
    
    [JsonProperty("like_count")]
    public int LikeCount { get; set; }

    [JsonProperty("hidden")]
    public bool IsHidden { get; set; }

    [JsonProperty("replies")]
    public CommentListResponse? Replies { get; set; }
}

public class CommentListResponse
{
    [JsonProperty("data")]
    public List<CommentResponse> Data { get; set; } = [];

    [JsonProperty("paging")]
    public Paging? Paging { get; set; }
}