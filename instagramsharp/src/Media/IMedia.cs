using RestSharp;
using InstagramSharp.Media.Models.Request;
using InstagramSharp.Media.Models.Response;

namespace InstagramSharp.Media;

public interface IMedia
{
    RestResponse<MediaResponse> Get(MediaGetRequest requestModel);
    RestResponse<MediaListResponse> List(MediaListRequest requestModel);
}