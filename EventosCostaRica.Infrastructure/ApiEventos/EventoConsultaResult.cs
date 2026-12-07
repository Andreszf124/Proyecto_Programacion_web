namespace EventosCostaRica.Infrastructure.ApiEventos;

public class EventoConsultaResult
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string Lugar { get; set; } = string.Empty;

    public DateTime Fecha { get; set; }

    public decimal Precio { get; set; }

    public string Banner { get; set; } = string.Empty;

    public int BoletosVendidos { get; set; }

    public int Capacidad { get; set; }
}
