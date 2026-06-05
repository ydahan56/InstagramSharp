using Newtonsoft.Json;

namespace InstagramSharp.Users.Models.Response;

public class UserStories
{
    [JsonProperty("data")]
    public List<StoryMedia> Data { get; set; } = [];
}
