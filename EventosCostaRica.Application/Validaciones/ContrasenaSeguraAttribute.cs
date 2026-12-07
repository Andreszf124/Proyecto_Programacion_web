using System.ComponentModel.DataAnnotations;
using EventosCostaRica.Domain;

namespace EventosCostaRica.Application.Validaciones
{
    public class ContrasenaSeguraAttribute : ValidationAttribute
    {
        public const string Mensaje = "La contraseña debe tener entre 8 y 50 caracteres, con letras y números.";

        public ContrasenaSeguraAttribute() : base(Mensaje)
        {
        }

        public override bool IsValid(object? value)
        {
            var contrasena = value as string;
            return string.IsNullOrEmpty(contrasena) || Usuario.ValidarReglaNegocioContrasenaSegura(contrasena);
        }
    }
}
