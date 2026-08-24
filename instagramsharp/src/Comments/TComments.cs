using RestSharp;
using InstagramSharp.Comments.Models.Request;
using InstagramSharp.Comments.Models.Response;

namespace InstagramSharp.Comments
{
    /// <summary>
    /// Default implementation of <see cref="IComments"/> that manages comments via the Instagram Graph API.
    /// </summary>
    public class TComments : IComments
    {
        private readonly IRestClient _client;

        /// <summary>
        /// Initializes a new instance of the <see cref="TComments"/> class.
        /// </summary>
        /// <param name="client">The REST client used to execute requests against the Instagram Graph API.</param>
        public TComments(IRestClient client)
        {
            _client = client;
        }

        /// <inheritdoc />
        public RestResponse<CommentCollection> List(CommentListRequest requestModel)
        {
            var request = new RestRequest(
                $"/{requestModel.MediaId}/comments",
                Method.Get);

            if (!string.IsNullOrWhiteSpace(requestModel.Fields))
                request.AddQueryParameter("fields", requestModel.Fields);

            if (requestModel.Limit.HasValue)
                request.AddQueryParameter("limit",
                    requestModel.Limit.Value.ToString());

            if (!string.IsNullOrWhiteSpace(requestModel.After))
                request.AddQueryParameter("after", requestModel.After);

            if (!string.IsNullOrWhiteSpace(requestModel.Before))
                request.AddQueryParameter("before", requestModel.Before);

            return _client.Execute<CommentCollection>(request);
        }

        /// <inheritdoc />
        public RestResponse<Comment> Get(CommentGetRequest requestModel)
        {
            var request = new RestRequest(
                $"/{requestModel.CommentId}",
                Method.Get);

            if (!string.IsNullOrWhiteSpace(requestModel.Fields))
                request.AddQueryParameter("fields",
                    requestModel.Fields);

            return _client.Execute<Comment>(request);
        }

        /// <inheritdoc />
        public RestResponse<CreateCommentResponse> Create(
            CommentCreateRequest requestModel)
        {
            var request = new RestRequest(
                $"/{requestModel.MediaId}/comments",
                Method.Post);

            request.AddParameter(
                "message",
                requestModel.Message);

            return _client.Execute<CreateCommentResponse>(request);
        }

        /// <inheritdoc />
        public RestResponse<CreateCommentResponse> Reply(
            CommentReplyRequest requestModel)
        {
            var request = new RestRequest(
                $"/{requestModel.CommentId}/replies",
                Method.Post);

            request.AddParameter(
                "message",
                requestModel.Message);

            return _client.Execute<CreateCommentResponse>(request);
        }

        /// <inheritdoc />
        public RestResponse<CommentCollection> ListReplies(
            CommentRepliesRequest requestModel)
        {
            var request = new RestRequest(
                $"/{requestModel.CommentId}/replies",
                Method.Get);

            return _client.Execute<CommentCollection>(request);
        }

        /// <inheritdoc />
        public RestResponse Delete(CommentDeleteRequest requestModel)
        {
            var request = new RestRequest(
                $"/{requestModel.CommentId}",
                Method.Delete);

            return _client.Execute(request);
        }
    }
}