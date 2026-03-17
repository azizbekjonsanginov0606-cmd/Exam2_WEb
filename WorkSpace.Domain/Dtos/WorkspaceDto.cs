namespace WorkSpace.Domain.Dtos
{
    public class WorkspaceDto
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
