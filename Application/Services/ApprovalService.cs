using Application.Models;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Application.Interfaces;

public class ApprovalService : IApprovalService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IApprovalRuleEngine _ruleEngine;

    public ApprovalService(IUnitOfWork unitOfWork, IApprovalRuleEngine ruleEngine)
    {
        _unitOfWork = unitOfWork;
        _ruleEngine = ruleEngine;
    }

    public async Task InitializeApprovalWorkflowAsync(ProjectProposal proposal)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var rules = await _unitOfWork.ApprovalRules.GetRulesForProposalAsync(
                proposal.Area, proposal.Type, proposal.EstimatedAmount);

            var result = _ruleEngine.GenerateApprovalSteps(proposal, rules);

            var pendingStatus = await _unitOfWork.ApprovalStatuses.GetByNameAsync("Pending");

            var existingSteps = (await _unitOfWork.ApprovalSteps.GetStepsByProposalIdAsync(proposal.Id)).ToList();

            var assignedUserIds = new HashSet<int>();

            foreach (var step in result.Steps)
            {
                bool alreadyExists = existingSteps.Any(s =>
                    s.StepOrder == step.StepOrder &&
                    s.ApproverRoleId == step.ApproverRoleId);

                if (alreadyExists)
                    continue;

                var user = await _unitOfWork.Users.FindFirstByRoleAsync(step.ApproverRoleId);

                if (user == null || assignedUserIds.Contains(user.Id))
                    continue;

                assignedUserIds.Add(user.Id);

                step.ApproverUserId = user.Id;
                step.User = user;
                step.Status = pendingStatus.Id;
                step.ApprovalStatus = pendingStatus;

                await _unitOfWork.ApprovalSteps.AddAsync(step);
            }

            proposal.Status = pendingStatus.Id;
            proposal.ApprovalStatus = pendingStatus;

            await _unitOfWork.ProjectProposals.UpdateAsync(proposal);
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task<ApprovalResult> ProcessApprovalStepAsync(long stepId, int userId, ApprovalAction action, string? observations)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var step = await _unitOfWork.ApprovalSteps.GetByIdAsync(stepId);
            if (step == null)
                return new ApprovalResult { Message = "Paso no encontrado." };

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null)
                return new ApprovalResult { Message = $"Usuario con ID {userId} no encontrado." };

            var pendingStatus = await _unitOfWork.ApprovalStatuses.GetByNameAsync("Pending");
            if (step.Status != pendingStatus.Id)
                return new ApprovalResult { Message = "Este paso ya fue procesado." };

            step.ApproverUserId = userId;
            step.Observations = observations ?? "";
            step.DecisionDate = DateTime.UtcNow;

            // Acción: Aprobar
            if (action == ApprovalAction.Approve)
            {
                var approved = await _unitOfWork.ApprovalStatuses.GetByNameAsync("Approved");
                step.Status = approved.Id;
                await _unitOfWork.ApprovalSteps.UpdateAsync(step);

                bool allApproved = await _unitOfWork.ApprovalSteps.AreAllStepsApprovedAsync(step.ProjectProposalId);
                if (allApproved)
                {
                    var proposal = await _unitOfWork.ProjectProposals.GetByIdAsync(step.ProjectProposalId);
                    proposal.Status = approved.Id;
                    await _unitOfWork.ProjectProposals.UpdateAsync(proposal);
                    await _unitOfWork.CommitAsync();
                    return new ApprovalResult { Message = "Propuesta aprobada." };
                }

                await _unitOfWork.CommitAsync();
                return new ApprovalResult { Message = "Paso aprobado." };
            }

            // Acción: Rechazar
            if (action == ApprovalAction.Reject)
            {
                var rejected = await _unitOfWork.ApprovalStatuses.GetByNameAsync("Rejected");

                step.Status = rejected.Id;
                await _unitOfWork.ApprovalSteps.UpdateAsync(step);

                var proposal = await _unitOfWork.ProjectProposals.GetByIdAsync(step.ProjectProposalId);
                proposal.Status = rejected.Id;
                await _unitOfWork.ProjectProposals.UpdateAsync(proposal);

                await _unitOfWork.CommitAsync();
                return new ApprovalResult { Message = "Propuesta rechazada." };
            }

            // Acción: Observar
            if (action == ApprovalAction.Observe)
            {
                var observed = await _unitOfWork.ApprovalStatuses.GetByNameAsync("Observed");

                step.Status = observed.Id;
                await _unitOfWork.ApprovalSteps.UpdateAsync(step);

                var proposal = await _unitOfWork.ProjectProposals.GetByIdAsync(step.ProjectProposalId);
                proposal.Status = observed.Id;
                await _unitOfWork.ProjectProposals.UpdateAsync(proposal);

                await _unitOfWork.CommitAsync();
                return new ApprovalResult { Message = "Propuesta observada." };
            }

            await _unitOfWork.CommitAsync();
            return new ApprovalResult { Message = "Acción desconocida." };
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<ProjectApprovalStep>> GetPendingStepsAsync(int userId)
    {
        return await _unitOfWork.ApprovalSteps.GetPendingStepsByUserIdAsync(userId);
    }

    public async Task<ApprovalStatus> GetProposalStatusAsync(Guid proposalId)
    {
        return await _unitOfWork.ApprovalStatuses.GetByProposalIdAsync(proposalId);
    }

    public async Task<IEnumerable<ApproverRole>> GetAvailableApproverRolesAsync()
    {
        return await _unitOfWork.ApprovalRules.GetAllApproverRolesAsync();
    }

    public async Task UpdateStepAsync(ProjectApprovalStep step)
    {
        await _unitOfWork.ApprovalSteps.UpdateAsync(step);
    }

    public async Task<ApprovalResult> ProcessStepByProject(Guid projectId, int stepOrder, int userId, ApprovalAction action, string? observation)
    {
        var step = await _unitOfWork.ApprovalSteps.GetByProjectIdAndOrderAsync(projectId, stepOrder);
        if (step == null)
            return new ApprovalResult { Message = "Paso no encontrado para el proyecto." };

        return await ProcessApprovalStepAsync(step.Id, userId, action, observation);
    }
}
