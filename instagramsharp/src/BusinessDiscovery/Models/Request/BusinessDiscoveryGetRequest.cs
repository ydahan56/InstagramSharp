namespace InstagramSharp.BusinessDiscovery.Models.Request;

public class BusinessDiscoveryGetRequest
{
    public string UserId { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string? Fields { get; set; } = "id,username,name,profile_picture_url,website";
}