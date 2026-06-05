using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

public class Cursors
{
    [JsonProperty("before")]
    public string? Before { get; set; }

    [JsonProperty("after")]
    public string? After { get; set; }
}
