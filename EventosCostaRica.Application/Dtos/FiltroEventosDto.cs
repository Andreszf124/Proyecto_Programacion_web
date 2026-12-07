namespace EventosCostaRica.Application.Dtos
{
    public class FiltroEventosDto
    {
        public string? Texto { get; set; }

        public DateTime? Desde { get; set; }

        public DateTime? Hasta { get; set; }

        public bool SoloDisponibles { get; set; }
    }
}
