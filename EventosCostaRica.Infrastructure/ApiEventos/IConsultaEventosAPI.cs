namespace EventosCostaRica.Infrastructure.ApiEventos;

public interface IConsultaEventosAPI
{
    Task<List<EventoConsultaResult>> ObtenerProximosAsync(CancellationToken cancellationToken = default);
}
