namespace WorkSpace.Domain.Dtos;

public class CreateBookingRequest
{
    public int CompanyId { get; set; }
    public int WorkspaceId { get; set; }
    public DateOnly BookingDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
