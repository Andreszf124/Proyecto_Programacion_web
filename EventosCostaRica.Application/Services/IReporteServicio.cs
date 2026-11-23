using EventosCostaRica.Application.Dtos;

namespace EventosCostaRica.Application.Services
{
    public interface IReporteServicio
    {
        Task<List<ReporteVentaDto>> ObtenerVentasPorEventoAsync(CancellationToken cancellationToken = default);
        Task<byte[]> GenerarCsvVentasAsync(CancellationToken cancellationToken = default);
    }
}
