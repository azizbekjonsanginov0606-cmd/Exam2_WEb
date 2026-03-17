using System.Collections.Generic;
using System.Threading.Tasks;
using WorkSpace.Domain.Dtos;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Interfaces;

public interface IBookingService
{
    Task<List<Booking>> GetCompanyBookingsAsync(int companyId);
    Task<ActionService<Booking>> CreateBookingAsync(CreateBookingRequest request);
    Task<ActionService<Booking>> UpdateBookingStatusAsync(int id, string status);
    Task<List<Booking>> GetBookingsByDateAsync(DateTime date);
    Task<BookingStatisticsDto> GetStatisticsAsync();
    Task<ActionService<Booking>> DeleteBookingAsync(int id);
}