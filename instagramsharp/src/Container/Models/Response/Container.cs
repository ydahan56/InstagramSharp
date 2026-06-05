using Newtonsoft.Json;

namespace InstagramSharp.Containers.Models.Response;

public class Container
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("status_code")]
    public string? StatusCode { get; set; }
}