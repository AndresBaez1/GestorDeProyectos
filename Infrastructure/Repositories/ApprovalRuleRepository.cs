using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ApprovalRuleRepository : IApprovalRuleRepository
{
    private readonly AppDbContext _context;

    public ApprovalRuleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ApprovalRule>> GetRulesForProposalAsync(int areaId, int typeId, decimal estimatedAmount)
    {
        return await _context.ApprovalRules
            .Where(r =>
                r.MinAmount <= estimatedAmount &&
                (r.MaxAmount == 0 || r.MaxAmount >= estimatedAmount) &&
                (r.Area == null || r.Area == areaId) &&
                (r.Type == null || r.Type == typeId))
            .OrderBy(r => r.StepOrder)
            .ToListAsync();
    }

    public async Task<IEnumerable<ApproverRole>> GetAllApproverRolesAsync()
    {
        return await _context.ApproverRoles
            .OrderBy(r => r.Id)
            .ToListAsync();
    }
    public async Task<IEnumerable<ApprovalRule>> GetAllApprovalRulesAsync()
    {
        return await _context.ApprovalRules
             .Include(a => a.ApproverRole)
             .ToListAsync();
    }
}
