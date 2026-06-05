using RestSharp;
using InstagramSharp.Stories.Models.Request;
using InstagramSharp.Stories.Models.Response;

namespace InstagramSharp.Stories;

public interface IStories
{
    RestResponse<StoriesData> Get(StoriesGetRequest requestModel);
}