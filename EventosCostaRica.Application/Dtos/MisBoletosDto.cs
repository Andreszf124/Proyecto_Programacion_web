namespace EventosCostaRica.Application.Dtos
{
    public class MisBoletosDto
    {
        public int IdEvento { get; set; }

        public string NombreEvento { get; set; } = string.Empty;

        public string Lugar { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public decimal Precio { get; set; }

        public List<string> Asientos { get; set; } = new List<string>();

        public decimal Total => Precio * Asientos.Count;

        public bool YaPaso => Fecha < DateTime.Now;
    }
}
