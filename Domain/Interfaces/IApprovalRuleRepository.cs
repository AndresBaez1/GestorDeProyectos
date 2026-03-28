using Domain.Entities;

namespace Domain.Interfaces;

public interface IApprovalRuleRepository
{
    Task<IEnumerable<ApprovalRule>> GetRulesForProposalAsync(int areaId, int typeId, decimal estimatedAmount);
    Task<IEnumerable<ApprovalRule>> GetAllApprovalRulesAsync();
    Task<IEnumerable<ApproverRole>> GetAllApproverRolesAsync();

}