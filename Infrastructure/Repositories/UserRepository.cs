using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.ApproverRole)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users
            .Include(u => u.ApproverRole)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .Include(u => u.ApproverRole)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> FindFirstByRoleAsync(int roleId)
    {
        return await _context.Users
            .Where(u => u.Role == roleId)
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync();
    }
}