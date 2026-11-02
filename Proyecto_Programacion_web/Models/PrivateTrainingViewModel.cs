using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Models;

public class PrivateTrainingViewModel
{
    [Required, Display(Name = "Entrenador")]
    public int EntrenadorId { get; set; }
    [Required, Display(Name = "Fecha preferida")]
    public DateTime FechaPreferida { get; set; } = DateTime.Now.AddDays(1);
    [MaxLength(500)] public string? Comentario { get; set; }
}
