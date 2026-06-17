using Newtonsoft.Json;

namespace InstagramSharp.Media.Models.Response;

public class MediaResponse : Media
{
    [JsonProperty("ig_id")]
    public string? IgId { get; set; }

    [JsonProperty("like_count")]
    public int LikeCount { get; set; }

    [JsonProperty("comments_count")]
    public int CommentsCount { get; set; }

    [JsonProperty("is_comment_enabled")]
    public bool IsCommentEnabled { get; set; }

    [JsonProperty("is_shared_to_feed")]
    public bool IsSharedToFeed { get; set; }

    [JsonProperty("media_product_type")]
    public string? MediaProductType { get; set; }

    [JsonProperty("shortcode")]
    public string? Shortcode { get; set; }
}