using EventosCostaRica.Application.Dtos;

namespace EventosCostaRica.Application.Services
{
    public interface IBoletoServicio
    {
        Task<List<string>> ObtenerAsientosOcupadosAsync(int idEvento, CancellationToken cancellationToken = default);
        Task<List<MisBoletosDto>> ObtenerMisBoletosAsync(int idUsuario, CancellationToken cancellationToken = default);
        Task<Respuesta<List<string>>> ComprarBoletosAsync(CompraDto compra, int idUsuario, CancellationToken cancellationToken = default);
    }
}
