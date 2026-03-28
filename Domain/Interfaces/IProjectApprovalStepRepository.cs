using Domain.Entities;

namespace Domain.Interfaces;

public interface IProjectApprovalStepRepository
{
    Task<ProjectApprovalStep?> GetByIdAsync(long id);
    Task AddAsync(ProjectApprovalStep step);
    Task UpdateAsync(ProjectApprovalStep step);
    Task<IEnumerable<ProjectApprovalStep>> GetPendingStepsByRoleAsync(int roleId);
    Task<IEnumerable<ProjectApprovalStep>> GetPendingStepsForProposalAsync(Guid proposalId);
    Task<IEnumerable<ProjectApprovalStep>>GetPendingStepsByUserIdAsync(int userId);
    Task<bool> AreAllStepsApprovedAsync(Guid projectProposalId); 
    Task<IEnumerable<ProjectApprovalStep>> GetStepsByProposalIdAsync(Guid proposalId);
    Task DeleteAllStepsByProposalIdAsync(Guid proposalId);
    Task<ProjectApprovalStep?> GetByProjectIdAndOrderAsync(Guid projectId, int stepOrder);
}