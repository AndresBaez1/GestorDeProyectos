using Domain.Entities;

namespace Domain.Interfaces;

public interface IProjectTypeRepository
{
    Task<ProjectType?> GetByIdAsync(int id);
    Task<IEnumerable<ProjectType>> GetAllAsync();
}