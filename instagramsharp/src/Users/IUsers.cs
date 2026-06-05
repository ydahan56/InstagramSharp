using RestSharp;
using InstagramSharp.Users.Models.Request;
using InstagramSharp.Users.Models.Response;

namespace InstagramSharp.Users;

public interface IUsers
{
    RestResponse<User> Get(UserGetRequest requestModel);
    RestResponse<UserPublishingLimit> GetPublishingLimit(UserPublishingLimitGetRequest requestModel);
    RestResponse<UserStories> GetStories(UserStoriesGetRequest requestModel);
    RestResponse<UserBusinessDiscovery> GetBusinessDiscovery(UserBusinessDiscoveryGetRequest requestModel);
    RestResponse<UserMentionedComment> GetMentionedComment(UserMentionedCommentGetRequest requestModel);
    RestResponse<UserMentionedMedia> GetMentionedMedia(UserMentionedMediaGetRequest requestModel);
}