using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ApproverRoleRepository : IApproverRoleRepository
{
    private readonly AppDbContext _context;

    public ApproverRoleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ApproverRole>> GetAllAsync()
    {
        return await _context.ApproverRoles
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .ToListAsync();
    }

    public async Task<ApproverRole?> GetByIdAsync(int id)
    {
        return await _context.ApproverRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<ApproverRole?> GetByNameAsync(string name)
    {
        return await _context.ApproverRoles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name.ToLower() == name.ToLower());
    }
}