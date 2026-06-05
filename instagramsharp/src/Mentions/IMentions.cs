using RestSharp;
using InstagramSharp.Mentions.Models.Request;
using InstagramSharp.Mentions.Models.Response;

namespace InstagramSharp.Mentions;

public interface IMentions
{
    RestResponse<MentionedTags> GetTags(MentionedTagsGetRequest requestModel);
    RestResponse<MentionedComment> GetComment(MentionedCommentGetRequest requestModel);
    RestResponse<MentionedMedia> GetMedia(MentionedMediaGetRequest requestModel);
    RestResponse<MentionReplyResponse> Reply(MentionReplyRequest requestModel);
}