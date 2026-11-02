using Proyecto_Programacion_web.Application.DTOs;

namespace Proyecto_Programacion_web.Application.Interfaces;

public interface IGymDashboardService
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ActividadDto>> GetActivitiesAsync(CancellationToken cancellationToken = default);
}
