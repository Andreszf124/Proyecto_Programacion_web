using EventosCostaRica.Domain;

namespace EventosCostaRica.Infrastructure.Repository;

public interface IRolRepository : IRepository<Rol>
{
    Task<Rol?> ObtenerPorNombreAsync(string nombre, CancellationToken cancellationToken = default);
}
