using RestSharp;
using InstagramSharp.Users.Models.Request;
using InstagramSharp.Users.Models.Response;

namespace InstagramSharp.Users;

public class TUsers : IUsers
{
    private readonly IRestClient _client;

    public TUsers(IRestClient client) => _client = client;

    public RestResponse<UserResponse> Get(UserGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);
            
        return _client.Execute<UserResponse>(request);
    }
}