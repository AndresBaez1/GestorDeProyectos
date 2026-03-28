using Application.Dtos;
using Application.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class MetadataService : IMetadataService
{
    private readonly AppDbContext _context;

    public MetadataService(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<IdNameDto> GetAreas()
    {
        return _context.Areas
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .Select(a => new IdNameDto { Id = a.Id, Name = a.Name })
            .ToList();
    }

    public IEnumerable<IdNameDto> GetProjectTypes()
    {
        return _context.ProjectTypes
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .Select(t => new IdNameDto { Id = t.Id, Name = t.Name })
            .ToList();
    }

    public IEnumerable<IdNameDto> GetStatuses()
    {
        return _context.ApprovalStatuses
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .Select(s => new IdNameDto { Id = s.Id, Name = s.Name })
            .ToList();
    }

    public IEnumerable<IdNameDto> GetApproverRoles()
    {
        return _context.ApproverRoles
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .Select(r => new IdNameDto { Id = r.Id, Name = r.Name })
            .ToList();
    }

    public IEnumerable<UserDto> GetUsers()
    {
        return _context.Users
            .Include(u => u.ApproverRole)
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = new IdNameDto
                {
                    Id = u.ApproverRole.Id,
                    Name = u.ApproverRole.Name
                }
            })
            .ToList();
    }
}
