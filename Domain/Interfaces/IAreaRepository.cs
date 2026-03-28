using Domain.Entities;
namespace Domain.Interfaces;

public interface IAreaRepository
{
    Task<IEnumerable<Area>> GetAllAsync();
    Task<Area> GetByIdAsync(int id);
}