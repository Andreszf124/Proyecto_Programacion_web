using EventosCostaRica.Domain;

namespace EventosCostaRica.Infrastructure.Repository;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default);

    Task<bool> ExisteCorreoAsync(string correo, int idUsuario, CancellationToken cancellationToken = default);

    Task<bool> TieneBoletosAsync(int idUsuario, CancellationToken cancellationToken = default);
}
