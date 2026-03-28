using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProjectApprovalStepRepository : IProjectApprovalStepRepository
{
    private readonly AppDbContext _context;

    public ProjectApprovalStepRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ProjectApprovalStep step)
    {
        await _context.ProjectApprovalSteps.AddAsync(step);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ProjectApprovalStep step)
    {
        _context.ProjectApprovalSteps.Update(step);
        await _context.SaveChangesAsync();
    }

    public async Task<ProjectApprovalStep?> GetByIdAsync(long id)
    {
        return await _context.ProjectApprovalSteps
            .Include(s => s.ApproverRole)
            .Include(s => s.User)
            .Include(s => s.ProjectProposal)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<ProjectApprovalStep>> GetPendingStepsByUserIdAsync(int userId)
    {
        return await _context.ProjectApprovalSteps
           .Where(s => s.ApproverUserId == userId && s.Status == (int)StepApprovalStatus.Pending)
           .Include(s => s.ApproverRole)
           .Include(s => s.ApprovalStatus)
           .Include(s => s.ProjectProposal)
           .ThenInclude(p => p.ProjectType)
           .Include(s => s.ProjectProposal.AreaNavegation)
           .Include(s => s.ProjectProposal.User)
           .OrderBy(s => s.StepOrder)
           .ToListAsync();
    }
    public async Task<bool> AreAllStepsApprovedAsync(Guid projectProposalId)
    {
        return !await _context.ProjectApprovalSteps
                   .AnyAsync(s => s.ProjectProposalId == projectProposalId &&
                   s.Status != (int)StepApprovalStatus.Approved);
    }

    public async Task<IEnumerable<ProjectApprovalStep>> GetByProposalIdAsync(Guid proposalId)
    {
        return await _context.ProjectApprovalSteps
            .Where(s => s.ProjectProposalId == proposalId)
            .OrderBy(s => s.StepOrder)
            .ToListAsync();
    }
    public async Task<ProjectApprovalStep?> GetByProjectIdAndOrderAsync(Guid projectId, int stepOrder)
    {
        return await _context.ProjectApprovalSteps
            .FirstOrDefaultAsync(s => s.ProjectProposalId == projectId && s.StepOrder == stepOrder);
    }

    public async Task DeleteAllStepsByProposalIdAsync(Guid proposalId)
    {
        var steps = await _context.ProjectApprovalSteps
            .Where(s => s.ProjectProposalId == proposalId)
            .ToListAsync();

        _context.ProjectApprovalSteps.RemoveRange(steps);

        await _context.SaveChangesAsync();
    }
    public async Task<IEnumerable<ProjectApprovalStep>> GetPendingStepsByRoleAsync(int roleId)
    {
        return await _context.ProjectApprovalSteps
           .Where(s => s.ApproverRoleId == roleId && s.Status == (int)StepApprovalStatus.Pending)
           .Include(s => s.ProjectProposal)
           .Include(s => s.User)
           .OrderBy(s => s.StepOrder)
           .ToListAsync();
    }
    public async Task<IEnumerable<ProjectApprovalStep>> GetPendingStepsForProposalAsync(Guid proposalId)
    {
        return await _context.ProjectApprovalSteps
            .Where(s => s.ProjectProposalId == proposalId && s.Status == (int)StepApprovalStatus.Pending)
            .Include(s => s.ApproverRole)
            .Include(s => s.User)
            .OrderBy(s => s.StepOrder)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectApprovalStep>> GetStepsByProposalIdAsync(Guid proposalId)
    {
        return await _context.ProjectApprovalSteps
            .Where(s => s.ProjectProposalId == proposalId)
            .Include(s => s.ApproverRole)
            .Include(s => s.User)
            .Include(s => s.ApprovalStatus)
            .OrderBy(s => s.StepOrder)
            .ToListAsync();
    }

}