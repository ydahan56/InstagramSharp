using RestSharp;
using InstagramSharp.Hashtags.Models.Request;
using InstagramSharp.Hashtags.Models.Response;

namespace InstagramSharp.Hashtags;

public interface IHashtags
{
    RestResponse<HashtagSearchResponse> Search(HashtagSearchRequest requestModel);
    RestResponse<Hashtag> Get(HashtagGetRequest requestModel);
    RestResponse<HashtagMedia> GetTopMedia(HashtagMediaRequest requestModel);
    RestResponse<HashtagMedia> GetRecentMedia(HashtagMediaRequest requestModel);
    RestResponse<RecentHashtagsResponse> GetRecentlySearched(RecentHashtagsRequest requestModel);
}