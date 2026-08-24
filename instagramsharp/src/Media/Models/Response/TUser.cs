using RestSharp;
using InstagramSharp.User.Models.Response;

namespace InstagramSharp.User;

/// <summary>
/// Default implementation of <see cref="IUser"/> that retrieves user profiles via the Instagram Graph API.
/// </summary>
public class TUser : IUser
{
    private readonly IRestClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="TUser"/> class.
    /// </summary>
    /// <param name="client">The REST client used to execute requests against the Instagram Graph API.</param>
    public TUser(IRestClient client) => _client = client;

    /// <inheritdoc />
    public RestResponse<UserResponse> Get(string userId, string fields = "id,username,biography,followers_count,follows_count,media_count,name")
    {
        var request = new RestRequest($"/{userId}", Method.Get);
        request.AddQueryParameter("fields", fields);
        return _client.Execute<UserResponse>(request);
    }
}