using RestSharp;
using InstagramSharp.User.Models.Response;

namespace InstagramSharp.User;

public class TUser : IUser
{
    private readonly IRestClient _client;

    public TUser(IRestClient client) => _client = client;

    public RestResponse<UserResponse> Get(string userId, string fields = "id,username,biography,followers_count,follows_count,media_count,name")
    {
        var request = new RestRequest($"/{userId}", Method.Get);
        request.AddQueryParameter("fields", fields);
        return _client.Execute<UserResponse>(request);
    }
}