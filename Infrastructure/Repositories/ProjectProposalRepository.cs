using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories;

public class ProjectProposalRepository : IProjectProposalRepository
{
    private readonly AppDbContext _context;

    public ProjectProposalRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectProposal?> GetByIdAsync(Guid id)
    {
        return await _context.ProjectProposals
            .Include(p => p.AreaNavegation)
            .Include(p => p.ProjectType)
            .Include(p => p.User).ThenInclude(u => u.ApproverRole)
            .Include(p => p.ApprovalStatus)
            .Include(p => p.ProjectApprovalSteps)
                .ThenInclude(s => s.ApproverRole)
            .Include(p => p.ProjectApprovalSteps)
                .ThenInclude(s => s.User).ThenInclude(u => u.ApproverRole)
            .Include(p => p.ProjectApprovalSteps)
                .ThenInclude(s => s.ApprovalStatus)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> IsDuplicateProjectAsync(string title, string description, int areaId, int typeId, int createdById)
    {
        return await _context.ProjectProposals.AnyAsync(p =>
            p.Title.ToLower() == title.ToLower() &&
            p.Description.ToLower() == description.ToLower() &&
            p.Area == areaId &&
            p.Type == typeId &&
            p.CreateBy == createdById
        );
    }
    public async Task<IEnumerable<ProjectProposal>> GetAllAsync()
    {
        return await _context.ProjectProposals
            .Include(p => p.ApprovalStatus)
            .Include(p => p.AreaNavegation)
            .Include(p => p.ProjectType)
            .Include(p => p.User)
            .ToListAsync();
    }

    public async Task AddAsync(ProjectProposal proposal)
    {
        await _context.ProjectProposals.AddAsync(proposal);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ProjectProposal proposal)
    {
        _context.ProjectProposals.Update(proposal);
        await _context.SaveChangesAsync();
    }

    public async Task<ApprovalStatus> GetStatusAsync(Guid proposalId)
    {
        var project = await _context.ProjectProposals
            .Include(p => p.ApprovalStatus)
            .SingleAsync(p => p.Id == proposalId);

        return project.ApprovalStatus;
    }

    public async Task<IEnumerable<ProjectProposal>> GetByTitleAsync(string title)
    {
        return await _context.ProjectProposals
            .Where(p => p.Title.Contains(title))
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectProposal>> GetByAmountGreaterThanAsync(decimal amount)
    {
        return await _context.ProjectProposals
            .Where(p => p.EstimatedAmount > amount)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectProposal>> GetByEstimatedDurationAsync(int months)
    {
        return await _context.ProjectProposals
            .Where(p => p.EstimatedDuration >= months)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectProposal>> GetByCreateByIdAsync(int userId)
    {
        return await _context.ProjectProposals
            .Where(p => p.CreateBy == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectProposal?>> GetByAreaIdAsync(int areaId)
    {
        return await _context.ProjectProposals
            .Where(p => p.Area == areaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectProposal?>> GetByTypeIdAsync(int typeId)
    {
        return await _context.ProjectProposals
            .Where(p => p.Type == typeId)
            .ToListAsync();
    }

    public async Task<bool> ExistsByTitleAsync(string title)
    {
        return await _context.ProjectProposals
            .AnyAsync(p => p.Title.ToLower() == title.ToLower());
    }   
     
    public async Task<IEnumerable<ProjectProposal>> SearchAsync(string? title, string? status, int? creatorId, int? approverId)
    {
        var query = _context.ProjectProposals
            .Include(p => p.AreaNavegation)
            .Include(p => p.ProjectType)
            .Include(p => p.User)
            .Include(p => p.ApprovalStatus)
            .Include(p => p.ProjectApprovalSteps)
                .ThenInclude(s => s.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(p => p.Title.Contains(title));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(p => p.ApprovalStatus.Name == status);

        if (creatorId.HasValue)
            query = query.Where(p => p.CreateBy == creatorId);

        if (approverId.HasValue)
            query = query.Where(p => p.ProjectApprovalSteps.Any(s => s.ApproverUserId == approverId));

        return await query.ToListAsync();
    }

}