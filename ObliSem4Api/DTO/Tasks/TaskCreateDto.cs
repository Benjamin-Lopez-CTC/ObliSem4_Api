using System.ComponentModel.DataAnnotations;
namespace ObliSem4Api.DTO.Tasks;

public class TaskCreateDto
{
    [Required(ErrorMessage = "El titulo es obligatorio.")]
    public string Title { get; set; } = string.Empty;
    [StringLength(500, ErrorMessage = "La descripción no puede tener mas de 500 caracteres.")]
    public string? Description { get; set; } = string.Empty;
    [Required(ErrorMessage = "La prioridad es obligatoria.")]
    [RegularExpression("^low$|^high$", ErrorMessage = "Prioridad invalida.")]
    public string Priority { get; set; } = string.Empty;
    public int? ProjectId { get; set; }
    public DateTime? DueDate { get; set; }
    [AllowedValues("red", "blue", "green", "yellow", "purple", "orange", null, ErrorMessage = "Color invalido.")]
    public string? AccentColor { get; set; }
    // Ubicacion (opcional, todo o nada)
    public double? ZoneLatitude { get; set; }
    public double? ZoneLongitude { get; set; }
    public int? ZoneRadiusMeters { get; set; }
    public string? ZoneAddress { get; set; }
    // Subtareas opcionales (lista parseada desde "-T" en el frontend)
    public List<string>? Subtasks { get; set; }
}