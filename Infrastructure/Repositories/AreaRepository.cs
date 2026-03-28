using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AreaRepository : IAreaRepository  
{
    private readonly AppDbContext _context;

    public AreaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Area>> GetAllAsync()
    {
        return await _context.Areas
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<Area?> GetByIdAsync(int id)
    {
        return await _context.Areas.FindAsync(id);
    }
}