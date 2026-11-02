using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Models;

public class PrivateClassViewModel
{
    public int Id { get; set; }
    [Required] public int EstudianteId { get; set; }
    [Required] public int EntrenadorId { get; set; }
    public int? SalaId { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Fecha { get; set; } = DateTime.Today.AddDays(1);
    [Required] public string HoraInicio { get; set; } = "07:00";
    [MaxLength(500), Display(Name = "Nota")] public string? Nota { get; set; }

    public DateTime Inicio => Fecha.Date.Add(TimeSpan.Parse(HoraInicio));
    public DateTime Fin => Inicio.AddHours(1);
}
