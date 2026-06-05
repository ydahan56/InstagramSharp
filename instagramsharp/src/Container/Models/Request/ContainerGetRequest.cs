namespace InstagramSharp.Containers.Models.Request;

public class ContainerGetRequest
{
    public string ContainerId { get; set; } = default!;
    public string? Fields { get; set; } = "id,status,status_code";
}