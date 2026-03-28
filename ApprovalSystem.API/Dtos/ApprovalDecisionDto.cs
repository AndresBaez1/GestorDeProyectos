using System.ComponentModel.DataAnnotations;

namespace ApprovalSystem.API.Dtos;

public class ApprovalDecisionDto
{
    [Required(ErrorMessage = "El ID del paso es obligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "ID de paso inválido")]
    public int StepOrder { get; set; } 

    [Required(ErrorMessage = "El usuario es obligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "ID de usuario inválido")]
    public int User { get; set; }

    [Required(ErrorMessage = "El estado de aprobación es obligatorio")]
    [Range(2, 4, ErrorMessage = "Estado inválido (use 2: aprobar, 3: rechazar, 4: observar)")]
    public int Status { get; set; }

    public string? Observation { get; set; }
}