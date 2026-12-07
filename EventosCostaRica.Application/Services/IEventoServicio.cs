using EventosCostaRica.Application.Dtos;

namespace EventosCostaRica.Application.Services
{
    public interface IEventoServicio
    {
        Task<List<EventoDto>> ObtenerEventosAsync(CancellationToken cancellationToken = default);
        Task<List<EventoDto>> ObtenerProximosEventosAsync(CancellationToken cancellationToken = default);
        Task<List<EventoDto>> BuscarProximosEventosAsync(FiltroEventosDto filtro, CancellationToken cancellationToken = default);
        Task<EventoDto?> ObtenerEventoPorIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Respuesta<EventoDto>> CrearEventoAsync(EventoDto evento, CancellationToken cancellationToken = default);
        Task<Respuesta<EventoDto>> ActualizarEventoAsync(EventoDto evento, CancellationToken cancellationToken = default);
        Task<Respuesta<EventoDto>> EliminarEventoAsync(int id, CancellationToken cancellationToken = default);
    }
}
