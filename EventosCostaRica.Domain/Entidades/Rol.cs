namespace EventosCostaRica.Domain;

public partial class Rol
{
    public const string Administrador = "Administrador";
    public const string Cliente = "Cliente";

    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
