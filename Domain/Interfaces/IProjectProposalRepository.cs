using Domain.Entities;

namespace Domain.Interfaces;

public interface IProjectProposalRepository
{
    Task<ProjectProposal?> GetByIdAsync(Guid id);
    Task<IEnumerable<ProjectProposal>> GetAllAsync();
    Task<bool> IsDuplicateProjectAsync(string title, string description, int areaId, int typeId, int createdById);
    Task<IEnumerable<ProjectProposal>> GetByCreateByIdAsync(int userId);
    Task<IEnumerable<ProjectProposal>> GetByTitleAsync(string title);
    Task<IEnumerable<ProjectProposal>> GetByEstimatedDurationAsync(int months);
    Task<IEnumerable<ProjectProposal>> GetByAmountGreaterThanAsync(decimal amount); 
    Task AddAsync(ProjectProposal proposal);
    Task UpdateAsync(ProjectProposal proposal);
    Task<ApprovalStatus?> GetStatusAsync(Guid proposalId);
    Task<IEnumerable<ProjectProposal?>> GetByAreaIdAsync(int areaId);
    Task<IEnumerable<ProjectProposal?>> GetByTypeIdAsync(int typeId);
    Task<bool> ExistsByTitleAsync(string title);
    Task<IEnumerable<ProjectProposal>> SearchAsync(string? title, string? status, int? creatorId, int? approverId);
}
