namespace InstagramSharp.Publishing.Models.Request;

public class ContainerStatusRequest
{
    public string ContainerId { get; set; } = default!;
    public string? Fields { get; set; } = "id,status,status_code";
}