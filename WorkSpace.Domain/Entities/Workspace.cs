namespace WorkSpace.Domain.Entities;

public class Workspace
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

