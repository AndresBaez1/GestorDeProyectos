using System.ComponentModel.DataAnnotations;

namespace ApprovalSystem.API.Dtos;

public class ProjectEditDto
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(255, ErrorMessage = "El título no debe superar los 255 caracteres")]
    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "La duración es obligatoria")]
    [Range(1, int.MaxValue, ErrorMessage = "La duración debe ser mayor a 0")]
    public int EstimatedDuration { get; set; }
}
