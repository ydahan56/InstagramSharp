using RestSharp;
using InstagramSharp.Comments.Models.Response;

namespace InstagramSharp.Comments;

/// <summary>
/// Default implementation of <see cref="IComment"/> that manages comments via the Instagram Graph API.
/// </summary>
public class TComment : IComment
{
    private readonly IRestClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="TComment"/> class.
    /// </summary>
    /// <param name="client">The REST client used to execute requests against the Instagram Graph API.</param>
    public TComment(IRestClient client) => _client = client;

    /// <inheritdoc />
    public RestResponse<CommentListResponse> GetForMedia(string mediaId, string fields = "id,text,timestamp,username,like_count")
    {
        var request = new RestRequest($"/{mediaId}/comments", Method.Get);
        request.AddQueryParameter("fields", fields);
        return _client.Execute<CommentListResponse>(request);
    }

    /// <inheritdoc />
    public RestResponse<CommentResponse> Get(string commentId, string fields = "id,text,timestamp,username,like_count")
    {
        var request = new RestRequest($"/{commentId}", Method.Get);
        request.AddQueryParameter("fields", fields);
        return _client.Execute<CommentResponse>(request);
    }

    /// <inheritdoc />
    public RestResponse<CommentResponse> Post(string mediaId, string message)
    {
        var request = new RestRequest($"/{mediaId}/comments", Method.Post);
        request.AddQueryParameter("message", message);
        return _client.Execute<CommentResponse>(request);
    }
}