using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Models;

public class SolicitudesViewModel
{
    public IReadOnlyList<SolicitudPlan> SolicitudesPlan { get; set; } = [];
    public IReadOnlyList<SolicitudEntrenamientoPrivado> SolicitudesEntrenamiento { get; set; } = [];
}
