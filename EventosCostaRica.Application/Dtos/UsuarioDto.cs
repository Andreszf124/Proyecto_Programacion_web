using System.ComponentModel.DataAnnotations;

namespace EventosCostaRica.Application.Dtos
{
    public class UsuarioDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ ]+$", ErrorMessage = "El nombre solo puede tener letras y espacios.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(150, ErrorMessage = "El correo no puede tener más de 150 caracteres.")]
        public string Correo { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [StringLength(50, ErrorMessage = "La contraseña no puede tener más de 50 caracteres.")]
        public string? Contrasena { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un rol.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un rol.")]
        public int? Fkrol { get; set; }

        public string Rol { get; set; } = string.Empty;
    }
}
