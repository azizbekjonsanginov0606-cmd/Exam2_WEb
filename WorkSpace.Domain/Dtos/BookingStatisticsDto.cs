namespace WorkSpace.Domain.Dtos;
   public class BookingStatisticsDto
{
    public int BookingCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public int CompanyCount { get; set; }

    public static explicit operator BookingStatisticsDto(List<dynamic> v)
    {
        throw new NotImplementedException();
    }
}
