using Domain.Entities;
using Domain.Enums;
using System;
using Application.Models;

namespace Application.Interfaces;

public interface IApprovalService
{
    Task InitializeApprovalWorkflowAsync(ProjectProposal proposal);
    Task<ApprovalResult> ProcessApprovalStepAsync(long stepId, int userId, ApprovalAction action, string? observations);
    Task<IEnumerable<ProjectApprovalStep>> GetPendingStepsAsync(int userId);
    Task<ApprovalStatus> GetProposalStatusAsync(Guid proposalId);
    Task<IEnumerable<ApproverRole>> GetAvailableApproverRolesAsync();
    Task UpdateStepAsync(ProjectApprovalStep step);
    Task<ApprovalResult> ProcessStepByProject(Guid projectId, int stepOrder, int userId, ApprovalAction action, string? observation);

}