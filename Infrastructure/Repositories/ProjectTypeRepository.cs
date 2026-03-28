using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProjectTypeRepository : IProjectTypeRepository
{
    private readonly AppDbContext _context;

    public ProjectTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectType>> GetAllAsync()
    {
        return await _context.ProjectTypes
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<ProjectType?> GetByIdAsync(int id)
    {
        return await _context.ProjectTypes.FindAsync(id);
    }
}