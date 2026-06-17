using Newtonsoft.Json;

namespace InstagramSharp.Media.Models.Response;

public class MediaListResponse
{
    [JsonProperty("data")]
    public List<Media> Data { get; set; } = [];

    [JsonProperty("paging")]
    public Paging? Paging { get; set; }
}

public class Paging
{
    [JsonProperty("cursors")]
    public Cursors? Cursors { get; set; }

    [JsonProperty("next")]
    public string? Next { get; set; }
}