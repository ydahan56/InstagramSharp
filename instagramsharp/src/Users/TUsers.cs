using RestSharp;
using InstagramSharp.Users.Models.Request;
using InstagramSharp.Users.Models.Response;

namespace InstagramSharp.Users;

/// <summary>
/// Default implementation of <see cref="IUsers"/> that retrieves user profiles via the Instagram Graph API.
/// </summary>
public class TUsers : IUsers
{
    private readonly IRestClient _client;

    /// <summary>
    /// Initializes a new instance of the <see cref="TUsers"/> class.
    /// </summary>
    /// <param name="client">The REST client used to execute requests against the Instagram Graph API.</param>
    public TUsers(IRestClient client) => _client = client;

    /// <inheritdoc />
    public RestResponse<UserResponse> Get(UserGetRequest requestModel)
    {
        var request = new RestRequest($"/{requestModel.UserId}", Method.Get);
        if (!string.IsNullOrWhiteSpace(requestModel.Fields))
            request.AddQueryParameter("fields", requestModel.Fields);
            
        return _client.Execute<UserResponse>(request);
    }
}