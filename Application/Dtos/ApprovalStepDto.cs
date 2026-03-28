namespace Application.Dtos;

public class ApprovalStepDto
{
    public long Id { get; set; }
    public int StepOrder { get; set; }
    public DateTime? DecisionDate { get; set; }
    public string? Observations { get; set; }

    public UserDto? ApproverUser { get; set; }
    public IdNameDto ApproverRole { get; set; } = null!;
    public IdNameDto Status { get; set; } = null!;
}
