using RestSharp;
using InstagramSharp.Comments.Models.Request;
using InstagramSharp.Comments.Models.Response;

namespace InstagramSharp.Comments
{
    public interface IComments
    {
        RestResponse<CommentCollection> List(CommentListRequest request);

        RestResponse<Comment> Get(CommentGetRequest request);

        RestResponse<CreateCommentResponse> Create(CommentCreateRequest request);

        RestResponse<CreateCommentResponse> Reply(CommentReplyRequest request);

        RestResponse<CommentCollection> ListReplies(CommentRepliesRequest request);

        RestResponse Delete(CommentDeleteRequest request);
    }
}