using EventosCostaRica.Domain;

namespace EventosCostaRica.Infrastructure.Repository;

public interface IEventoRepository : IRepository<Evento>
{
    Task<List<Evento>> ObtenerProximosAsync(CancellationToken cancellationToken = default);

    Task<bool> ExisteEventoAsync(string nombre, DateTime fecha, int idEvento, CancellationToken cancellationToken = default);
}
