using RestSharp;
using InstagramSharp.Mentions.Models.Request;
using InstagramSharp.Mentions.Models.Response;

namespace InstagramSharp.Mentions;

/// <summary>
/// Default implementation of <see cref="IMentions"/> that manages mentions via the Instagram Graph API.
/// </summary>
public class TMentions : IMentions
{
    private readonly IRestClient _instagramApi;

    /// <summary>
    /// Initializes a new instance of the <see cref="TMentions"/> class.
    /// </summary>
    /// <param name="instagramApi">The REST client used to execute requests against the Instagram Graph API.</param>
    public TMentions(IRestClient instagramApi) => _instagramApi = instagramApi;

    /// <inheritdoc />
    public RestResponse<MentionedTags> GetTags(MentionedTagsGetRequest requestModel)
        => _instagramApi.Execute<MentionedTags>(new RestRequest($"/{requestModel.UserId}/tags", Method.Get));

    /// <inheritdoc />
    public RestResponse<MentionedComment> GetComment(MentionedCommentGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        var fieldName = "mentioned_comment";
        var subField = "comment_id";
        request.AddQueryParameter("fields", $"{fieldName}.{subField}({requestModel.CommentId}){{{requestModel.Fields}}}");
        return _instagramApi.Execute<MentionedComment>(request);
    }

    /// <inheritdoc />
    public RestResponse<MentionedMedia> GetMedia(MentionedMediaGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        var fieldName = "mentioned_media";
        var subField = "media_id";
        request.AddQueryParameter("fields", $"{fieldName}.{subField}({requestModel.MediaId}){{{requestModel.Fields}}}");
        return _instagramApi.Execute<MentionedMedia>(request);
    }

    /// <inheritdoc />
    public RestResponse<MentionReplyResponse> Reply(MentionReplyRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}/mentions", Method.Post);
        request.AddParameter("message", requestModel.Message);
        if (!string.IsNullOrWhiteSpace(requestModel.CommentId))
            request.AddParameter("comment_id", requestModel.CommentId);
        if (!string.IsNullOrWhiteSpace(requestModel.MediaId))
            request.AddParameter("media_id", requestModel.MediaId);
        return _instagramApi.Execute<MentionReplyResponse>(request);
    }
}