using EventosCostaRica.Domain;

namespace EventosCostaRica.Infrastructure.Repository;

public interface IBoletoRepository : IRepository<Boleto>
{
    Task<List<Boleto>> ObtenerPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);

    Task<List<Boleto>> ObtenerPorEventoAsync(int idEvento, CancellationToken cancellationToken = default);

    Task<bool> CrearBoletosAsync(List<Boleto> boletos, CancellationToken cancellationToken = default);
}
