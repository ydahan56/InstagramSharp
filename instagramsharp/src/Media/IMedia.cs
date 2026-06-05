using InstagramSharp.Media.Models.Request;
using InstagramSharp.Media.Models.Response;
using RestSharp;

namespace InstagramSharp.Media;

public interface IMedia
{
    RestResponse<MediaData> Get(MediaGetRequest requestModel);

    RestResponse<MediaData> GetChildren(MediaChildrenGetRequest requestModel);
}