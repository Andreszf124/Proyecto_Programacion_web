using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Models;

public class PlanRequestViewModel
{
    [Required, Display(Name = "Entrenador")]
    public int EntrenadorId { get; set; }
    [MaxLength(500), Display(Name = "Comentario")]
    public string? ComentarioEstudiante { get; set; }
}

public class PlanResponseViewModel
{
    public int SolicitudId { get; set; }
    [Required, StringLength(120)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(2000)] public string Detalle { get; set; } = string.Empty;
    public bool Aceptar { get; set; }
}
