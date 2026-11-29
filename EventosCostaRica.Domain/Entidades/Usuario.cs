using System.Text.RegularExpressions;

namespace EventosCostaRica.Domain;

public partial class Usuario
{
    public const int LargoMinimoContrasena = 8;

    public const int LargoMaximoContrasena = 50;

    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public int Fkrol { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Rol FkrolNavigation { get; set; } = null!;

    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();

    public bool EsAdministrador()
    {
        return FkrolNavigation != null && FkrolNavigation.Nombre == Rol.Administrador;
    }

    public static bool ValidarReglaNegocioContrasenaSegura(string contrasena)
    {
        return !string.IsNullOrWhiteSpace(contrasena)
            && contrasena.Length >= LargoMinimoContrasena
            && contrasena.Length <= LargoMaximoContrasena
            && Regex.IsMatch(contrasena, "[A-Za-z]")
            && Regex.IsMatch(contrasena, "[0-9]");
    }
}
