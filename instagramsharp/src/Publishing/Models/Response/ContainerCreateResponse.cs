using Newtonsoft.Json;

namespace InstagramSharp.Publishing.Models.Response;

public class ContainerCreateResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
