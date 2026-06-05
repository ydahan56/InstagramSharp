namespace InstagramSharp.Publishing.Models.Request;

public class ContainerCreateRequest
{
    public string UserId { get; set; } = default!;
    public string? ImageUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string? Caption { get; set; }
    public string? MediaType { get; set; }
    public string? Children { get; set; }
    public string? IsCarouselItem { get; set; }
}
