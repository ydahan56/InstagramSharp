using RestSharp;
using InstagramSharp.Users.Models.Request;
using InstagramSharp.Users.Models.Response;

namespace InstagramSharp.Users;

public class TUsers : IUsers
{
    private readonly IRestClient _instagramApi;

    public TUsers(IRestClient instagramApi) => _instagramApi = instagramApi;

    public RestResponse<User> Get(UserGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);

        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);

        return _instagramApi.Execute<User>(request);
    }

    public RestResponse<UserPublishingLimit> GetPublishingLimit(UserPublishingLimitGetRequest requestModel)
        => _instagramApi.Execute<UserPublishingLimit>(new RestRequest($"/{requestModel.UserId}/content_publishing_limit", Method.Get));

    public RestResponse<UserStories> GetStories(UserStoriesGetRequest requestModel)
        => _instagramApi.Execute<UserStories>(new RestRequest($"/{requestModel.UserId}/stories", Method.Get));

    public RestResponse<UserBusinessDiscovery> GetBusinessDiscovery(UserBusinessDiscoveryGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        request.AddQueryParameter("fields", $"business_discovery.username({requestModel.Username}){{{requestModel.Fields}}}");
        return _instagramApi.Execute<UserBusinessDiscovery>(request);
    }

    public RestResponse<UserMentionedComment> GetMentionedComment(UserMentionedCommentGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        request.AddQueryParameter("fields", $"mentioned_comment.comment_id({requestModel.CommentId}){{{requestModel.Fields}}}");
        return _instagramApi.Execute<UserMentionedComment>(request);
    }

    public RestResponse<UserMentionedMedia> GetMentionedMedia(UserMentionedMediaGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        request.AddQueryParameter("fields", $"mentioned_media.media_id({requestModel.MediaId}){{{requestModel.Fields}}}");
        return _instagramApi.Execute<UserMentionedMedia>(request);
    }
}