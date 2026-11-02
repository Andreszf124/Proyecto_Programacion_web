using Proyecto_Programacion_web.Application.DTOs;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Application.Services;

public sealed class GymDashboardService(IRepository<Estudiante> estudiantes, IRepository<Entrenador> entrenadores, IRepository<Sala> salas, IRepository<Actividad> actividades) : IGymDashboardService
{
    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var activities = await actividades.GetAllAsync(cancellationToken);
        var today = DateTime.Today;
        return new DashboardDto(
            (await estudiantes.GetAllAsync(cancellationToken)).Count,
            (await entrenadores.GetAllAsync(cancellationToken)).Count,
            (await salas.GetAllAsync(cancellationToken)).Count,
            activities.Count(a => a.Inicio.Date == today));
    }

    public async Task<IReadOnlyList<ActividadDto>> GetActivitiesAsync(CancellationToken cancellationToken = default)
    {
        var activities = await actividades.GetAllAsync(cancellationToken);
        return activities.Select(a => new ActividadDto(a.Id, a.Nombre, a.Sala.Nombre, a.Entrenador.Usuario.NombreCompleto, a.Inicio, a.Fin)).ToList();
    }
}
