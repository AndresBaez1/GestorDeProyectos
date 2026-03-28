using Microsoft.AspNetCore.Mvc;
using ApprovalSystem.API.Dtos;
using Application.Interfaces;
using Application.Dtos;
using Domain.Enums;
using Domain.Entities;

namespace ApprovalSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectProposalService _projectService;
    private readonly IApprovalService _approvalService;

    public ProjectsController(IProjectProposalService projectService, IApprovalService approvalService)
    {
        _projectService = projectService;
        _approvalService = approvalService;
    }
    [HttpPost]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProject([FromBody] ProjectCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var project = new ProjectProposal
        {
            Title = dto.Title,
            Description = dto.Description,
            EstimatedAmount = dto.EstimatedAmount,
            EstimatedDuration = dto.EstimatedDuration,
            Area = dto.Area,
            Type = dto.Type,
            CreateBy = dto.User
            
        };

        await _projectService.CreateProjectProposalAsync(project);

        return Ok(new MessageResponseDto { Message = "Proyecto creado exitosamente" });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProjectProposalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProjectById(Guid id)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var proyecto = await _projectService.GetProjectByIdAsync(id);

        if (proyecto == null)
            return NotFound(new ErrorResponseDto { Error = "Proyecto no encontrado" });

        return Ok(proyecto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ProjectShortDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchProjects(
    [FromQuery] string? title,
    [FromQuery] string? status,
    [FromQuery] int? creatorId,
    [FromQuery] int? approverId)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var proyectos = await _projectService.SearchAsync(title, status, creatorId, approverId);
        return Ok(proyectos);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Edit(Guid id, [FromBody] ProjectEditDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var actualizado = await _projectService.EditAsync(id, dto.Title, dto.Description, dto.EstimatedDuration);

        if (!actualizado)
            return BadRequest(new ErrorResponseDto { Error = "Solo se puede editar un proyecto en estado Observado" });

        return Ok(new MessageResponseDto { Message = "Proyecto editado correctamente" });
    }

    [HttpPost("{id}/decision")]
    [ProducesResponseType(typeof(MessageResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Decide(Guid id, [FromBody] ApprovalDecisionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (dto.Status < 2 || dto.Status > 4)
        {
            return BadRequest(new ErrorResponseDto { Error = "Código de estado no válido. Use 2 (Aprobar), 3 (Rechazar) o 4 (Observar)." });
        }

        var action = dto.Status switch
        {
            2 => ApprovalAction.Approve,
            3 => ApprovalAction.Reject,
            4 => ApprovalAction.Observe,
            _ => throw new ArgumentException("Código de estado no válido")
        };

        var result = await _approvalService.ProcessStepByProject(
            id,
            dto.StepOrder,       
            dto.User,
            action,
            dto.Observation
        );

        return Ok(new MessageResponseDto { Message = result.Message });
    }

}