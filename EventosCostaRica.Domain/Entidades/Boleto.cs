namespace EventosCostaRica.Domain;

public partial class Boleto
{
    public const string FilasValidas = "ABCDEFGHIJ";
    public const int MaximoPorCompra = 10;

    public int Id { get; set; }

    public int Fkevento { get; set; }

    public int Fkusuario { get; set; }

    public string Fila { get; set; } = null!;

    public int Numero { get; set; }

    public DateTime FechaCompra { get; set; }

    public virtual Evento FkeventoNavigation { get; set; } = null!;

    public virtual Usuario FkusuarioNavigation { get; set; } = null!;

    public string CodigoAsiento()
    {
        return Fila + Numero;
    }

    public bool ValidarReglaNegocioAsientoValido()
    {
        return Fila.Length == 1
            && FilasValidas.Contains(Fila)
            && Numero >= 1
            && Numero <= Evento.AsientosPorFila;
    }

    public static Boleto? DesdeCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo) || codigo.Length < 2)
        {
            return null;
        }

        var fila = codigo.Substring(0, 1).ToUpper();

        if (!int.TryParse(codigo.Substring(1), out var numero))
        {
            return null;
        }

        return new Boleto { Fila = fila, Numero = numero };
    }
}
