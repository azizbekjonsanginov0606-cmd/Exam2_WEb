
using WorkSpace.Domain.Dtos;
using WorkSpace.Domain.Entities;

namespace WorkSpace.Infrastructure.Interfaces;

public interface ICompanyService
{
    Task<List<Company>> GetAllAsync();
    Task<Company?> GetByIdAsync(int id);
    Task<ActionService<Company>> CreateAsync(Company company);
    Task<ActionService<Company>> UpdateAsync(int id, Company company);
    Task<ActionService<Company>> DeleteAsync(int id);
}
