using Domain.Entities;
using Domain.Interfaces;
using Application.Dtos;
using Application.Interfaces;

namespace Application.Services;

public class ProjectProposalService : IProjectProposalService
{
    private readonly IApprovalService _approvalService;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectProposalService(
        IApprovalService approvalService,
        IUnitOfWork unitOfWork)
    {
        _approvalService = approvalService;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> ProjectExistAsync(ProjectProposalDto dto)
    {
        return await _unitOfWork.ProjectProposals.IsDuplicateProjectAsync(
            dto.Title,
            dto.Description,
            dto.Area.Id,
            dto.Type.Id,
            dto.CreateBy.Id);
    }

    public async Task<bool> ProjectExistsByTitleAsync(string title)
    {
        return await _unitOfWork.ProjectProposals.ExistsByTitleAsync(title);
    }

    public async Task CreateProjectProposalAsync(ProjectProposal project)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            if (await _unitOfWork.ProjectProposals.ExistsByTitleAsync(project.Title))
                throw new InvalidOperationException("Ya existe un proyecto con ese título.");

            var status = await _unitOfWork.ApprovalStatuses.GetByNameAsync("Pending");

            project.Status = status.Id;
            project.CreateAt = DateTime.UtcNow;

            await _unitOfWork.ProjectProposals.AddAsync(project);
            await _approvalService.InitializeApprovalWorkflowAsync(project);

            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task<ProjectProposalDto?> GetProjectByIdAsync(Guid id)
    {
        var proyecto = await _unitOfWork.ProjectProposals.GetByIdAsync(id);
        if (proyecto == null) return null;

        return new ProjectProposalDto
        {
            Id = proyecto.Id,
            Title = proyecto.Title,
            Description = proyecto.Description,
            EstimatedAmount = proyecto.EstimatedAmount,
            EstimatedDuration = proyecto.EstimatedDuration,

            Area = new IdNameDto
            {
                Id = proyecto.AreaNavegation.Id,
                Name = proyecto.AreaNavegation.Name
            },
            Status = new IdNameDto
            {
                Id = proyecto.ApprovalStatus.Id,
                Name = proyecto.ApprovalStatus.Name
            },
            Type = new IdNameDto
            {
                Id = proyecto.ProjectType.Id,
                Name = proyecto.ProjectType.Name
            },
            CreateBy = new UserDto
            {
                Id = proyecto.User.Id,
                Name = proyecto.User.Name,
                Email = proyecto.User.Email,
                Role = new IdNameDto
                {
                    Id = proyecto.User.ApproverRole.Id,
                    Name = proyecto.User.ApproverRole.Name
                }
            },
            Steps = proyecto.ProjectApprovalSteps
                .OrderBy(s => s.StepOrder)
                .Select(s => new ApprovalStepDto
                {
                    Id = s.Id,
                    StepOrder = s.StepOrder,
                    DecisionDate = s.DecisionDate,
                    Observations = s.Observations,
                    ApproverUser = s.User == null ? null : new UserDto
                    {
                        Id = s.User.Id,
                        Name = s.User.Name,
                        Email = s.User.Email,
                        Role = new IdNameDto
                        {
                            Id = s.User.ApproverRole.Id,
                            Name = s.User.ApproverRole.Name
                        }
                    },
                    ApproverRole = new IdNameDto
                    {
                        Id = s.ApproverRole.Id,
                        Name = s.ApproverRole.Name
                    },
                    Status = new IdNameDto
                    {
                        Id = s.ApprovalStatus.Id,
                        Name = s.ApprovalStatus.Name
                    }
                }).ToList()
        };
    }

    public async Task<List<ProjectShortDto>> SearchAsync(string? title, string? status, int? creatorId, int? approverId)
    {
        var proyectos = await _unitOfWork.ProjectProposals.SearchAsync(title, status, creatorId, approverId);

        return proyectos.Select(p => new ProjectShortDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            AreaName = p.AreaNavegation.Name,
            TypeName = p.ProjectType.Name,
            EstimatedAmount = p.EstimatedAmount,
            EstimatedDuration = p.EstimatedDuration,
            Status = p.ApprovalStatus.Name
        }).ToList();
    }

    public async Task<bool> EditAsync(Guid id, string title, string description, int duration)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var proyecto = await _unitOfWork.ProjectProposals.GetByIdAsync(id);

            if (proyecto == null || proyecto.Status != 4) // 4 = Observed
                return false;

            // Modificar los datos
            proyecto.Title = title;
            proyecto.Description = description;
            proyecto.EstimatedDuration = duration;

            // Cambiar a estado "Pending"
            var pendingStatus = await _unitOfWork.ApprovalStatuses.GetByNameAsync("Pending");
            proyecto.Status = pendingStatus.Id;

            // Eliminar pasos anteriores
            await _unitOfWork.ApprovalSteps.DeleteAllStepsByProposalIdAsync(proyecto.Id);

            // Guardar cambios
            await _unitOfWork.ProjectProposals.UpdateAsync(proyecto);

            // Reiniciar flujo de aprobación
            await _approvalService.InitializeApprovalWorkflowAsync(proyecto);

            await _unitOfWork.CommitAsync();
            return true;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}