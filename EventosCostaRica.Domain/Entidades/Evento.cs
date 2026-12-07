namespace EventosCostaRica.Domain;

public partial class Evento
{
    public const int CantidadFilas = 10;
    public const int AsientosPorFila = 10;
    public const int Capacidad = CantidadFilas * AsientosPorFila;

    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Lugar { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal Precio { get; set; }

    public string Banner { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();

    public bool ValidarReglaNegocioFechaFutura(DateTime ahora)
    {
        return Fecha > ahora;
    }

    public bool ValidarReglaNegocioPrecio()
    {
        return Precio >= 0;
    }

    public bool EstaVendido(int boletosVendidos)
    {
        return boletosVendidos >= Capacidad;
    }
}
