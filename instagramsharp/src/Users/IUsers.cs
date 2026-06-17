using RestSharp;
using InstagramSharp.Users.Models.Request;
using InstagramSharp.Users.Models.Response;

namespace InstagramSharp.Users;

public interface IUsers
{
    RestResponse<UserResponse> Get(UserGetRequest requestModel);
}