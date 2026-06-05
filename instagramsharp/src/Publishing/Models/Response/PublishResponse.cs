using Newtonsoft.Json;

namespace InstagramSharp.Publishing.Models.Response;

public class PublishResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
