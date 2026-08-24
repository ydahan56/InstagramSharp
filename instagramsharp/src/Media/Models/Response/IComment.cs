using RestSharp;
using InstagramSharp.Comments.Models.Response;

namespace InstagramSharp.Comments;

/// <summary>
/// Provides operations for retrieving and creating comments on media items.
/// </summary>
public interface IComment
{
    /// <summary>
    /// Retrieves the comments for a given media item.
    /// </summary>
    /// <param name="mediaId">The ID of the media item.</param>
    /// <param name="fields">The comma-separated list of fields to retrieve for each comment.</param>
    /// <returns>The REST response containing the collection of comments.</returns>
    RestResponse<CommentListResponse> GetForMedia(string mediaId, string fields = "id,text,timestamp,username,like_count");

    /// <summary>
    /// Retrieves a single comment by its ID.
    /// </summary>
    /// <param name="commentId">The ID of the comment to retrieve.</param>
    /// <param name="fields">The comma-separated list of fields to retrieve.</param>
    /// <returns>The REST response containing the comment.</returns>
    RestResponse<CommentResponse> Get(string commentId, string fields = "id,text,timestamp,username,like_count");

    /// <summary>
    /// Posts a new comment on a media item.
    /// </summary>
    /// <param name="mediaId">The ID of the media item to comment on.</param>
    /// <param name="message">The text of the comment.</param>
    /// <returns>The REST response containing the created comment.</returns>
    RestResponse<CommentResponse> Post(string mediaId, string message);
}