using WorkSpace.Domain.Dtos;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Interfaces;

public interface IWorkspaceService
{
    Task<List<Workspace>> GetAllAsync();
    Task<Workspace?> GetByIdAsync(int id);
    Task<List<Workspace>> GetByRoomAsync(int roomId);
    Task<ActionService<Workspace>> CreateAsync(Workspace workspace);
    Task<ActionService<Workspace>> UpdateAsync(int id, Workspace workspace);
    Task<ActionService<Workspace>> DeleteAsync(int id);
}
