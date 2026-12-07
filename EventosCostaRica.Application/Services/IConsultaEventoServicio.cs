using EventosCostaRica.Application.Dtos;

namespace EventosCostaRica.Application.Services
{
    public interface IConsultaEventoServicio
    {
        Task<List<EventoDto>> ObtenerProximosEventosAsync(CancellationToken cancellationToken = default);
    }
}
