using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ApprovalStatusRepository : IApprovalStatusRepository
{
    private readonly AppDbContext _context;

    public ApprovalStatusRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApprovalStatus> GetByNameAsync(string name)
    {
        return await _context.ApprovalStatuses
            .FirstOrDefaultAsync(s => s.Name.ToLower() == name.ToLower());
    }

    public async Task<ApprovalStatus> GetByProposalIdAsync(Guid proposalId)
    {
        var proposal = await _context.ProjectProposals
            .Include(p => p.ApprovalStatus)
            .FirstOrDefaultAsync(p => p.Id == proposalId);

        return proposal?.ApprovalStatus;
    }

    public async Task<IEnumerable<ApprovalStatus>> GetAllAsync()
    {
        return await _context.ApprovalStatuses
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();
    }   

    public async Task<ApprovalStatus> GetByIdAsync(int id)
    {
        return await _context.ApprovalStatuses.FindAsync(id);
    }
   
}