using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApprovalSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MetadataController : ControllerBase
{
    private readonly IMetadataService _metadata;

    public MetadataController(IMetadataService metadata)
    {
        _metadata = metadata;
    }

    [HttpGet("Areas")]
    public IActionResult GetAreas() => Ok(_metadata.GetAreas());

    [HttpGet("ProjectTypes")]
    public IActionResult GetProjectTypes() => Ok(_metadata.GetProjectTypes());

    [HttpGet("ApprovalStatuses")]
    public IActionResult GetStatuses() => Ok(_metadata.GetStatuses());

    [HttpGet("Roles")]
    public IActionResult GetApproverRoles() => Ok(_metadata.GetApproverRoles());

    [HttpGet("Users")]
    public IActionResult GetUsers() => Ok(_metadata.GetUsers());
}