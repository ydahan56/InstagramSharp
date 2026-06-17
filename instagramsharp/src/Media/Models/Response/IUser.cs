using RestSharp;
using InstagramSharp.User.Models.Response;

namespace InstagramSharp.User;

public interface IUser
{
    RestResponse<UserResponse> Get(string userId, string fields = "id,username,biography,followers_count,follows_count,media_count,name");
}