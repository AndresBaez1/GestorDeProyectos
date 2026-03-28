using Application.Models;
using Domain.Entities;


namespace Application.Interfaces;

public interface IApprovalRuleEngine
{
    ApprovalResult GenerateApprovalSteps(ProjectProposal proposal, IEnumerable<ApprovalRule> rules);
}
