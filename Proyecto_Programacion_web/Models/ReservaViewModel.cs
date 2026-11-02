using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Models;

public class ReservaViewModel
{
    [Required] public int SalaId { get; set; }
    [Required] public int EntrenadorId { get; set; }
    [Required] public DateTime Inicio { get; set; } = DateTime.Now;
    [Required] public DateTime Fin { get; set; } = DateTime.Now.AddHours(1);
}
