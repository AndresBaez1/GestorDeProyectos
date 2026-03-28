
namespace Application.Dtos;

public class ProjectShortDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string AreaName { get; set; } = null!;
    public string TypeName { get; set; } = null!;
    public decimal EstimatedAmount { get; set; }
    public int EstimatedDuration { get; set; }
}
