using System.Globalization;
using System.Text;
using EventosCostaRica.Application.Dtos;

namespace EventosCostaRica.Application.Services
{
    public class GeneradorCsv : IGeneradorCsv
    {
        public string GenerarVentas(List<ReporteVentaDto> ventas)
        {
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

            return csv.ToString();
        }

        private static string LimpiarTexto(string texto)
        {
            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        }
    }
}
