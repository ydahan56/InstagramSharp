using RestSharp;
using InstagramSharp.Users.Models.Request;
using InstagramSharp.Users.Models.Response;

namespace InstagramSharp.Users;

/// <summary>
/// Provides operations for retrieving Instagram user profile information.
/// </summary>
public interface IUsers
{
    /// <summary>
    /// Retrieves a user's profile information.
    /// </summary>
    /// <param name="requestModel">The request specifying the user ID and fields to retrieve.</param>
    /// <returns>The REST response containing the user's profile.</returns>
    RestResponse<UserResponse> Get(UserGetRequest requestModel);
}