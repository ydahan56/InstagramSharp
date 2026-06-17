using RestSharp;
using InstagramSharp.Comments.Models.Response;

namespace InstagramSharp.Comments;

public interface IComment
{
    RestResponse<CommentListResponse> GetForMedia(string mediaId, string fields = "id,text,timestamp,username,like_count");
    RestResponse<CommentResponse> Get(string commentId, string fields = "id,text,timestamp,username,like_count");
    RestResponse<CommentResponse> Post(string mediaId, string message);
}