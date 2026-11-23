using System.Globalization;
using System.Text;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.Application.Services
{
    public class ReporteServicio : IReporteServicio
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly AutoMapper.IMapper _mapper;

        public ReporteServicio(IEventoRepository eventoRepository, AutoMapper.IMapper mapper)
        {
            _eventoRepository = eventoRepository;
            _mapper = mapper;
        }

        public async Task<List<ReporteVentaDto>> ObtenerVentasPorEventoAsync(CancellationToken cancellationToken = default)
        {
            var eventos = await _eventoRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<ReporteVentaDto>>(eventos);
        }

        public async Task<byte[]> GenerarCsvVentasAsync(CancellationToken cancellationToken = default)
        {
            var ventas = await ObtenerVentasPorEventoAsync(cancellationToken);
            var csv = new StringBuilder();

            csv.AppendLine("Evento;Fecha;Capacidad;Vendidos;Ocupacion;Precio;Ingresos");

            foreach (var venta in ventas)
            {
                csv.AppendLine(string.Join(";",
                    LimpiarTexto(venta.NombreEvento),
                    venta.Fecha.ToString("yyyy-MM-dd HH:mm"),
                    venta.Capacidad,
                    venta.BoletosVendidos,
                    venta.PorcentajeOcupacion + "%",
                    venta.Precio.ToString("0.00", CultureInfo.InvariantCulture),
                    venta.Ingresos.ToString("0.00", CultureInfo.InvariantCulture)));
            }

            // El BOM permite que Excel muestre bien las tildes
            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray();
        }

        private static string LimpiarTexto(string texto)
        {
            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        }
    }
}
