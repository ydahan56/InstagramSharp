using RestSharp;
using InstagramSharp.User.Models.Response;

namespace InstagramSharp.User;

/// <summary>
/// Provides operations for retrieving Instagram user profile information.
/// </summary>
public interface IUser
{
    /// <summary>
    /// Retrieves a user's profile information.
    /// </summary>
    /// <param name="userId">The ID of the user to retrieve.</param>
    /// <param name="fields">The comma-separated list of fields to retrieve.</param>
    /// <returns>The REST response containing the user's profile.</returns>
    RestResponse<UserResponse> Get(string userId, string fields = "id,username,biography,followers_count,follows_count,media_count,name");
}