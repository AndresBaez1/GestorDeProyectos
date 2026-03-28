using Application.Interfaces;
using Application.Models;
using Domain.Entities;
using Domain.Enums;


public class ApprovalRuleEngine : IApprovalRuleEngine
{
    public ApprovalResult GenerateApprovalSteps(ProjectProposal proposal, IEnumerable<ApprovalRule> rules)
    {
        var applicableRules = rules
            .Where(r => IsRuleApplicable(r, proposal))
            .ToList();

        var steps = applicableRules
            .GroupBy(r => r.StepOrder)
            .Select(g =>
                g.OrderByDescending(r => GetRuleSpecificityScore(r))
                 .ThenBy(r => r.Id)
                 .First()
            )
            .OrderBy(r => r.StepOrder)
            .Select(rule => CreateApprovalStep(proposal.Id, rule))
            .ToList();

        return new ApprovalResult
        {
            Steps = steps,
            Message = GetResultMessage(steps)
        };
    }

    private bool IsRuleApplicable(ApprovalRule rule, ProjectProposal proposal)
    {
        return (rule.Area == null || rule.Area == proposal.Area) &&
               (rule.Type == null || rule.Type == proposal.Type) &&
               proposal.EstimatedAmount >= rule.MinAmount &&
               (rule.MaxAmount == 0 || proposal.EstimatedAmount <= rule.MaxAmount);
    }

    private int GetRuleSpecificityScore(ApprovalRule rule)
    {
        int score = 0;
        if (rule.Area != null) score += 4;
        if (rule.Type != null) score += 2;
        if (rule.MinAmount > 0 || rule.MaxAmount > 0) score += 1;
        return score;
    }

    private ProjectApprovalStep CreateApprovalStep(Guid proposalId, ApprovalRule rule)
    {
        return new ProjectApprovalStep
        {
            ProjectProposalId = proposalId,
            StepOrder = rule.StepOrder,
            ApproverRoleId = rule.ApproverRoleId,
            Status = (int)StepApprovalStatus.Pending
        };
    }

    private string GetResultMessage(List<ProjectApprovalStep> steps)
    {
        if (!steps.Any())
            return "No se encontraron reglas aplicables para esta propuesta.";

        return steps.Count == 1
            ? "1 paso de aprobación generado correctamente."
            : $"{steps.Count} pasos de aprobación generados correctamente.";
    }
}

