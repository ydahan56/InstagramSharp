using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class User
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("username")]
    public string? Username { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("ig_id")]
    public string? IgId { get; set; }
}