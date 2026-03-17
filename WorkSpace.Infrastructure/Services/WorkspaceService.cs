using Dapper;
using Microsoft.Extensions.Logging;
using WorkSpace.Domain.Dtos;
using WorkSpace.Domain.Entities;
using WorkSpace.Infrastructure.Interfaces;

namespace WorkSpace.Infrastructure.Services
{
    public class WorkspaceService : IWorkspaceService
    {
        private readonly IDbConnectionContext _context;
        private readonly ILogger<WorkspaceService> _logger;

        public WorkspaceService(IDbConnectionContext context, ILogger<WorkspaceService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Workspace>> GetAllAsync()
        {
            using var db = _context.CreateConnection();

            var workspaces = await db.QueryWithLogAsync<Workspace>("SELECT * FROM workspaces", null, _logger);

            return workspaces.ToList();
        }

        public async Task<Workspace?> GetByIdAsync(int id)
        {
            using var db = _context.CreateConnection();

            var workspace = await db.QueryWithLogAsync<Workspace>("SELECT * FROM workspaces WHERE id=@Id", new { Id = id }, _logger);

            return workspace.FirstOrDefault();
        }

        public async Task<List<Workspace>> GetByRoomAsync(int roomId)
        {
            using var db = _context.CreateConnection();

            var workspaces = await db.QueryWithLogAsync<Workspace>("SELECT * FROM workspaces WHERE room_id=@RoomId", new { RoomId = roomId }, _logger);

            return workspaces.ToList();
        }

        public async Task<ActionService<Workspace>> CreateAsync(Workspace workspace)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = @"
            INSERT INTO workspaces(room_id, name, type, created_at)
            VALUES (@RoomId, @Name, @Type, now())
            RETURNING id;
        ";

                var id = await db.ExecuteScalarWithLogAsync<int>(sql, workspace, _logger);
                workspace.Id = id;

                return new ActionService<Workspace>
                {
                    Success = true,
                    Message = "Workspace successfully created",
                    Data = workspace
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating workspace");
                return new ActionService<Workspace>
                {
                    Success = false,
                    Message = "Failed to create workspace",
                    Data = null
                };
            }
        }

        public async Task<ActionService<Workspace>> UpdateAsync(int id, Workspace workspace)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = @"
            UPDATE workspaces
            SET name = @Name,
                type = @Type,
                room_id = @RoomId
            WHERE id = @Id
        ";

                var rows = await db.ExecuteWithLogAsync(sql, new { workspace.Name, workspace.Type, workspace.RoomId, Id = id }, _logger);

                if (rows == 0)
                    return new ActionService<Workspace> { Success = false, Message = "Workspace not found", Data = null };

                workspace.Id = id;
                return new ActionService<Workspace> { Success = true, Message = "Workspace successfully updated", Data = workspace };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating workspace");
                return new ActionService<Workspace> { Success = false, Message = "Failed to update workspace", Data = null };
            }
        }

        public async Task<ActionService<Workspace>> DeleteAsync(int id)
        {
            try
            {
                using var db = _context.CreateConnection();
                var sql = "DELETE FROM workspaces WHERE id = @Id";
                var rows = await db.ExecuteWithLogAsync(sql, new { Id = id }, _logger);

                return new ActionService<Workspace>
                {
                    Success = rows > 0,
                    Message = rows > 0 ? "Workspace successfully deleted" : "Workspace not found",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting workspace");
                return new ActionService<Workspace> { Success = false, Message = "Failed to delete workspace", Data = null };
            }
        }
    }
}