using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Models;

public class ReservaViewModel
{
    public int Id { get; set; }
    [Required] public int SalaId { get; set; }
    [Required] public int EntrenadorId { get; set; }
    [Required, DataType(DataType.Date)] public DateTime Fecha { get; set; } = DateTime.Today;
    [Required] public string HoraInicio { get; set; } = "07:00";
    public DateTime Inicio => Fecha.Date.Add(TimeSpan.Parse(HoraInicio));
    public DateTime Fin => Inicio.AddHours(1);
}

public class ReservaCalendarioViewModel
{
    public DateTime Semana { get; set; }
    public DateTime DiaSeleccionado { get; set; }
    public IReadOnlyList<DateTime> Dias { get; set; } = [];
    public IReadOnlyList<ReservaCalendarioItemViewModel> Eventos { get; set; } = [];
    public ReservaViewModel Reserva { get; set; } = new();
}

public class ReservaCalendarioItemViewModel
{
    public int Id { get; set; }
    public bool EsReserva { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Sala { get; set; } = string.Empty;
    public string Entrenador { get; set; } = string.Empty;
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public bool PuedeEditar { get; set; }
}
