using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;
using WorkSpace.Domain.Entities;
using WorkSpace.Domain.Dtos;
using WorkSpace.Infrastructure.Interfaces;

namespace WorkSpace.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly IDbConnectionContext _context;
        private readonly ILogger<BookingService> _logger;

        public BookingService(IDbConnectionContext context, ILogger<BookingService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Booking>> GetCompanyBookingsAsync(int companyId)
        {
            using var db = _context.CreateConnection();
            var sql = @"
            SELECT
                id,
                company_id AS CompanyId,
                workspace_id AS WorkspaceId,
                booking_date AS BookingDate,
                start_time AS StartTime,
                end_time AS EndTime,
                total_price AS TotalPrice,
                status,
                created_at AS CreatedAt
            FROM bookings
            WHERE company_id = @CompanyId";
            var bookings = await db.QueryWithLogAsync<Booking>(
            sql,
            new { CompanyId = companyId },
            _logger
        );

            return bookings.ToList();
        }

        public async Task<ActionService<Booking>> CreateBookingAsync(CreateBookingRequest request)
        {
            try
            {
                using var db = _context.CreateConnection();

                var sql = @"
            INSERT INTO bookings(company_id, workspace_id, booking_date, start_time, end_time, total_price, status, created_at)
            VALUES (@CompanyId, @WorkspaceId, @BookingDate, @StartTime, @EndTime, @TotalPrice, @Status, now())
            RETURNING id;
        ";

                var booking = new Booking
                {
                    CompanyId = request.CompanyId,
                    WorkspaceId = request.WorkspaceId,
                    BookingDate = request.BookingDate,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    TotalPrice = (decimal)(request.EndTime - request.StartTime).TotalHours * await GetPricePerHour(request.WorkspaceId),
                    Status = "confirmed"
                };

                var id = await db.ExecuteScalarWithLogAsync<int>(sql, booking, _logger);
                booking.Id = id;

                return new ActionService<Booking>
                {
                    Success = true,
                    Message = "Booking successfully created",
                    Data = booking
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating booking");
                return new ActionService<Booking>
                {
                    Success = false,
                    Message = "Failed to create booking",
                    Data = null
                };
            }
        }

        public async Task<ActionService<Booking>> UpdateBookingStatusAsync(int id, string status)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = "UPDATE bookings SET status = @Status WHERE id = @Id";
                var rows = await db.ExecuteWithLogAsync(sql, new { Status = status, Id = id }, _logger);

                if (rows == 0)
                    return new ActionService<Booking> { Success = false, Message = "Booking not found", Data = null };

                return new ActionService<Booking>
                {
                    Success = true,
                    Message = $"Booking status updated to {status}",
                    Data = new Booking { Id = id, Status = status }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating booking status");
                return new ActionService<Booking> { Success = false, Message = "Failed to update booking status", Data = null };
            }
        }

        public async Task<ActionService<Booking>> DeleteBookingAsync(int id)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = "DELETE FROM bookings WHERE id = @Id";
                var rows = await db.ExecuteWithLogAsync(sql, new { Id = id }, _logger);

                return new ActionService<Booking>
                {
                    Success = rows > 0,
                    Message = rows > 0 ? "Booking successfully deleted" : "Booking not found",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting booking");
                return new ActionService<Booking> { Success = false, Message = "Failed to delete booking", Data = null };
            }
        }

        public async Task<List<Booking>> GetBookingsByDateAsync(DateTime date)
        {
            using var db = _context.CreateConnection();

            var bookings = await db.QueryWithLogAsync<Booking>(
                "SELECT * FROM bookings WHERE booking_date = @Date",
                new { Date = date.Date },
                _logger
            );

            return bookings.ToList();
        }

        public async Task<BookingStatisticsDto> GetStatisticsAsync()
        {
            using var db = _context.CreateConnection();

            string sql = @"
                SELECT 
                    COUNT(*) AS BookingCount,
                    COALESCE(SUM(total_price),0) AS TotalRevenue,
                    COUNT(DISTINCT company_id) AS CompanyCount
                FROM bookings;
            ";

            var stats = await db.QueryWithLogAsync<BookingStatisticsDto>(sql, null, _logger);

            return stats.FirstOrDefault() ?? new BookingStatisticsDto();
        }

        private async Task<decimal> GetPricePerHour(int workspaceId)
        {
            using var db = _context.CreateConnection();

            var sql = @"
        SELECT r.price_per_hour
        FROM workspaces w
        JOIN rooms r ON w.room_id = r.id
        WHERE w.id = @WorkspaceId
    ";

            var price = await db.ExecuteScalarWithLogAsync<decimal>(
                sql,
                new { WorkspaceId = workspaceId },
                _logger
            );

            return price;
        }
    }
}