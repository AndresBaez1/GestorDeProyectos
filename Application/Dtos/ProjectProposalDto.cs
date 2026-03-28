namespace Application.Dtos;
public class ProjectProposalDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal EstimatedAmount { get; set; }
    public int EstimatedDuration { get; set; }

    public IdNameDto Area { get; set; } = null!;
    public IdNameDto Status { get; set; } = null!;
    public IdNameDto Type { get; set; } = null!;
    public UserDto CreateBy { get; set; } = null!;
    public List<ApprovalStepDto> Steps { get; set; } = new();
}