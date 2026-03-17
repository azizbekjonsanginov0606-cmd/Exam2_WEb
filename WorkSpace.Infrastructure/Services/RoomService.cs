using Dapper;
using Microsoft.Extensions.Logging;
using WorkSpace.Domain.Dtos;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Interfaces;

namespace WorkSpace.Infrastructure.Services
{
    public class RoomService : IRoomService
    {
        private readonly IDbConnectionContext _context;
        private readonly ILogger<RoomService> _logger;

        public RoomService(IDbConnectionContext context, ILogger<RoomService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Room>> GetAllAsync()
        {
            using var db = _context.CreateConnection();

            var rooms = await db.QueryWithLogAsync<Room>("SELECT * FROM rooms", null, _logger);

            return rooms.ToList();
        }

        public async Task<Room?> GetByIdAsync(int id)
        {
            using var db = _context.CreateConnection();

            var room = await db.QueryWithLogAsync<Room>("SELECT * FROM rooms WHERE id=@Id", new { Id = id }, _logger);

            return room.FirstOrDefault();
        }

        public async Task<ActionService<Room>> CreateAsync(Room room)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = @"
            INSERT INTO rooms(name, capacity, price_per_hour, created_at)
            VALUES (@Name, @Capacity, @PricePerHour, now())
            RETURNING id;
        ";

                var id = await db.ExecuteScalarWithLogAsync<int>(sql, room, _logger);
                room.Id = id;

                return new ActionService<Room>
                {
                    Success = true,
                    Message = "Room successfully created",
                    Data = room
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating room");
                return new ActionService<Room>
                {
                    Success = false,
                    Message = "Failed to create room",
                    Data = null
                };
            }
        }

        public async Task<ActionService<Room>> UpdateAsync(int id, Room room)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = @"
            UPDATE rooms
            SET name = @Name,
                capacity = @Capacity,
                price_per_hour = @PricePerHour
            WHERE id = @Id
        ";

                var rows = await db.ExecuteWithLogAsync(sql, new { room.Name, room.Capacity, room.PricePerHour, Id = id }, _logger);

                if (rows == 0)
                    return new ActionService<Room> { Success = false, Message = "Room not found", Data = null };

                room.Id = id;
                return new ActionService<Room> { Success = true, Message = "Room successfully updated", Data = room };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating room");
                return new ActionService<Room> { Success = false, Message = "Failed to update room", Data = null };
            }
        }

        public async Task<ActionService<Room>> DeleteAsync(int id)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = "DELETE FROM rooms WHERE id = @Id";
                var rows = await db.ExecuteWithLogAsync(sql, new { Id = id }, _logger);

                return new ActionService<Room>
                {
                    Success = rows > 0,
                    Message = rows > 0 ? "Room successfully deleted" : "Room not found",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting room");
                return new ActionService<Room> { Success = false, Message = "Failed to delete room", Data = null };
            }
        }
    }
}