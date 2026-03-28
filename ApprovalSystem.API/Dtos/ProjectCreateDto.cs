using System.ComponentModel.DataAnnotations;

namespace ApprovalSystem.API.Dtos;

public class ProjectCreateDto
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(255, ErrorMessage = "El título no debe superar los 255 caracteres")]
    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "El monto estimado es obligatorio")]
    [Range(0, double.MaxValue, ErrorMessage = "El monto debe ser mayor o igual a 0")]
    public decimal EstimatedAmount { get; set; }

    [Required(ErrorMessage = "La duración estimada es obligatoria")]
    [Range(1, int.MaxValue, ErrorMessage = "La duración debe ser mayor a 0")]
    public int EstimatedDuration { get; set; }

    [Required(ErrorMessage = "El área es obligatoria")]
    public int Area { get; set; }

    [Required(ErrorMessage = "El tipo de proyecto es obligatorio")]
    public int Type { get; set; }

    [Required(ErrorMessage = "El usuario creador es obligatorio")]
    public int User { get; set; }
}