using Newtonsoft.Json;

namespace InstagramSharp.Stories.Models.Response;

public class StoriesData
{
    [JsonProperty("data")]
    public List<StoryMedia> Data { get; set; } = [];
}
