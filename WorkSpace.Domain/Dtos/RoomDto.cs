namespace WorkSpace.Domain.Dtos
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }
        public decimal PricePerHour { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
