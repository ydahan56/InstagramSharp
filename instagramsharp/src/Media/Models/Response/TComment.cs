using RestSharp;
using InstagramSharp.Comments.Models.Response;

namespace InstagramSharp.Comments;

public class TComment : IComment
{
    private readonly IRestClient _client;

    public TComment(IRestClient client) => _client = client;

    public RestResponse<CommentListResponse> GetForMedia(string mediaId, string fields = "id,text,timestamp,username,like_count")
    {
        var request = new RestRequest($"/{mediaId}/comments", Method.Get);
        request.AddQueryParameter("fields", fields);
        return _client.Execute<CommentListResponse>(request);
    }

    public RestResponse<CommentResponse> Get(string commentId, string fields = "id,text,timestamp,username,like_count")
    {
        var request = new RestRequest($"/{commentId}", Method.Get);
        request.AddQueryParameter("fields", fields);
        return _client.Execute<CommentResponse>(request);
    }

    public RestResponse<CommentResponse> Post(string mediaId, string message)
    {
        var request = new RestRequest($"/{mediaId}/comments", Method.Post);
        request.AddQueryParameter("message", message);
        return _client.Execute<CommentResponse>(request);
    }
}