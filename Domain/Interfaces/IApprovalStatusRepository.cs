using Domain.Entities;

namespace Domain.Interfaces;

public interface IApprovalStatusRepository
{
    Task<IEnumerable<ApprovalStatus>> GetAllAsync();
    Task<ApprovalStatus?> GetByIdAsync(int id);
    Task<ApprovalStatus?> GetByNameAsync(string name);
    Task<ApprovalStatus?> GetByProposalIdAsync(Guid proposalId);
}