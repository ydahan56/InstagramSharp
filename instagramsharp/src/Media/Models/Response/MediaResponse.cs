using Newtonsoft.Json;

namespace InstagramSharp.Media.Models.Response;

/// <summary>
/// Represents a detailed media item, extending <see cref="Media"/> with additional engagement and publishing details.
/// </summary>
public class MediaResponse : Media
{
    /// <summary>
    /// The Instagram-scoped media ID.
    /// </summary>
    [JsonProperty("ig_id")]
    public string? IgId { get; set; }

    /// <summary>
    /// The number of likes the media item has received.
    /// </summary>
    [JsonProperty("like_count")]
    public int LikeCount { get; set; }

    /// <summary>
    /// The number of comments the media item has received.
    /// </summary>
    [JsonProperty("comments_count")]
    public int CommentsCount { get; set; }

    /// <summary>
    /// Indicates whether comments are enabled for the media item.
    /// </summary>
    [JsonProperty("is_comment_enabled")]
    public bool IsCommentEnabled { get; set; }

    /// <summary>
    /// Indicates whether the media item is shared to the account's feed.
    /// </summary>
    [JsonProperty("is_shared_to_feed")]
    public bool IsSharedToFeed { get; set; }

    /// <summary>
    /// The product type of the media item (e.g., FEED, STORY, REELS).
    /// </summary>
    [JsonProperty("media_product_type")]
    public string? MediaProductType { get; set; }

    /// <summary>
    /// The shortcode used to construct the media item's permalink.
    /// </summary>
    [JsonProperty("shortcode")]
    public string? Shortcode { get; set; }
}