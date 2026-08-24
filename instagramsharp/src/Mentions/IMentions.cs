using RestSharp;
using InstagramSharp.Mentions.Models.Request;
using InstagramSharp.Mentions.Models.Response;

namespace InstagramSharp.Mentions;

/// <summary>
/// Provides operations for retrieving and replying to media and comment mentions.
/// </summary>
public interface IMentions
{
    /// <summary>
    /// Retrieves media items in which the account has been tagged.
    /// </summary>
    /// <param name="requestModel">The request specifying the account.</param>
    /// <returns>The REST response containing the tagged media.</returns>
    RestResponse<MentionedTags> GetTags(MentionedTagsGetRequest requestModel);

    /// <summary>
    /// Retrieves a comment in which the account has been mentioned.
    /// </summary>
    /// <param name="requestModel">The request specifying the account, comment ID, and fields to retrieve.</param>
    /// <returns>The REST response containing the mentioned comment.</returns>
    RestResponse<MentionedComment> GetComment(MentionedCommentGetRequest requestModel);

    /// <summary>
    /// Retrieves a media item in which the account has been mentioned.
    /// </summary>
    /// <param name="requestModel">The request specifying the account, media ID, and fields to retrieve.</param>
    /// <returns>The REST response containing the mentioned media.</returns>
    RestResponse<MentionedMedia> GetMedia(MentionedMediaGetRequest requestModel);

    /// <summary>
    /// Replies to a mention on a comment or media item.
    /// </summary>
    /// <param name="requestModel">The request specifying the account, message, and target comment or media.</param>
    /// <returns>The REST response containing the created reply.</returns>
    RestResponse<MentionReplyResponse> Reply(MentionReplyRequest requestModel);
}