using WorkSpace.Domain.Dtos;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Interfaces;

public interface IRoomService
{
    Task<List<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<ActionService<Room>> CreateAsync(Room room);
    Task<ActionService<Room>> UpdateAsync(int id, Room room);
    Task<ActionService<Room>> DeleteAsync(int id);
}
