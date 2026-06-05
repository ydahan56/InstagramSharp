using Newtonsoft.Json;

namespace InstagramSharp.Comments.Models.Response;

public class Paging
{
    [JsonProperty("cursors")]
    public Cursors? Cursors { get; set; }

    [JsonProperty("next")]
    public string? Next { get; set; }

    [JsonProperty("previous")]
    public string? Previous { get; set; }
}
