using EventosCostaRica.Application.Dtos;

namespace EventosCostaRica.Application.Services
{
    public interface IGeneradorCsv
    {
        string GenerarVentas(List<ReporteVentaDto> ventas);
    }
}
