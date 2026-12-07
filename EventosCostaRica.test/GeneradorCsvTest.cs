using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;

namespace EventosCostaRica.test
{
    public class GeneradorCsvTest
    {
        [Fact]
        public void GenerarVentas_IncluyeEncabezadoYUnaLineaPorEvento()
        {
            var ventas = new List<ReporteVentaDto>
            {
                new() { NombreEvento = "Festival \"Verano\"", Fecha = new DateTime(2027, 2, 1, 19, 0, 0), Capacidad = 100, BoletosVendidos = 25, Precio = 10000 }
            };

            var lineas = new GeneradorCsv().GenerarVentas(ventas).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            Assert.Equal("Evento;Fecha;Capacidad;Vendidos;Ocupacion;Precio;Ingresos", lineas[0]);
            Assert.Equal("\"Festival \"\"Verano\"\"\";2027-02-01 19:00;100;25;25%;10000.00;250000.00", lineas[1]);
        }
    }
}
