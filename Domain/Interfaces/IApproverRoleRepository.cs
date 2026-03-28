using Domain.Entities;

namespace Domain.Interfaces;

public interface IApproverRoleRepository
{
    Task<ApproverRole?> GetByIdAsync(int id);
    Task<IEnumerable<ApproverRole>> GetAllAsync();
    Task<ApproverRole> GetByNameAsync(string name);
}