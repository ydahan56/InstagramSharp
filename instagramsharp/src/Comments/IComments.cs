using RestSharp;
using InstagramSharp.Comments.Models.Request;
using InstagramSharp.Comments.Models.Response;

namespace InstagramSharp.Comments
{
    /// <summary>
    /// Provides operations for listing, retrieving, creating, replying to, and deleting comments on Instagram media.
    /// </summary>
    public interface IComments
    {
        /// <summary>
        /// Lists comments for a given media item.
        /// </summary>
        /// <param name="request">The request specifying the media and pagination options.</param>
        /// <returns>The REST response containing the collection of comments.</returns>
        RestResponse<CommentCollection> List(CommentListRequest request);

        /// <summary>
        /// Retrieves a single comment by its ID.
        /// </summary>
        /// <param name="request">The request specifying the comment ID and fields to retrieve.</param>
        /// <returns>The REST response containing the comment.</returns>
        RestResponse<Comment> Get(CommentGetRequest request);

        /// <summary>
        /// Creates a new comment on a media item.
        /// </summary>
        /// <param name="request">The request specifying the media and comment message.</param>
        /// <returns>The REST response containing the created comment's ID.</returns>
        RestResponse<CreateCommentResponse> Create(CommentCreateRequest request);

        /// <summary>
        /// Replies to an existing comment.
        /// </summary>
        /// <param name="request">The request specifying the parent comment and reply message.</param>
        /// <returns>The REST response containing the created reply's ID.</returns>
        RestResponse<CreateCommentResponse> Reply(CommentReplyRequest request);

        /// <summary>
        /// Lists replies to a given comment.
        /// </summary>
        /// <param name="request">The request specifying the parent comment and pagination options.</param>
        /// <returns>The REST response containing the collection of replies.</returns>
        RestResponse<CommentCollection> ListReplies(CommentRepliesRequest request);

        /// <summary>
        /// Deletes a comment.
        /// </summary>
        /// <param name="request">The request specifying the comment to delete.</param>
        /// <returns>The REST response for the delete operation.</returns>
        RestResponse Delete(CommentDeleteRequest request);
    }
}