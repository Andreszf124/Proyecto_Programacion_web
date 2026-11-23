namespace EventosCostaRica.Application.Dtos
{
    public class ReporteVentaDto
    {
        public int IdEvento { get; set; }

        public string NombreEvento { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public int Capacidad { get; set; }

        public int BoletosVendidos { get; set; }

        public decimal Precio { get; set; }

        public decimal Ingresos => BoletosVendidos * Precio;

        public int PorcentajeOcupacion => Capacidad == 0 ? 0 : BoletosVendidos * 100 / Capacidad;
    }
}
