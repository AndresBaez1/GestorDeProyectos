using Domain.Entities;

namespace Application.Models;

public class ApprovalResult
{
    public List<ProjectApprovalStep> Steps { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}

