using Newtonsoft.Json;

namespace InstagramSharp.Publishing.Models.Response;

public class ContainerStatusResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("status_code")]
    public string? StatusCode { get; set; }
}