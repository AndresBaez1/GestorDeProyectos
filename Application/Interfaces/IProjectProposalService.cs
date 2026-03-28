using Application.Dtos;
using Domain.Entities;

namespace Application.Interfaces;

public interface IProjectProposalService
{
    Task CreateProjectProposalAsync(ProjectProposal project);

    Task<bool> ProjectExistAsync(ProjectProposalDto dto);

    Task<ProjectProposalDto?> GetProjectByIdAsync(Guid id);

    Task<List<ProjectShortDto>> SearchAsync(string? title, string? status, int? creatorId, int? approverId);

    Task<bool> EditAsync(Guid id, string title, string description, int duration);

}