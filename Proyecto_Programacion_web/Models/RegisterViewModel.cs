using System.ComponentModel.DataAnnotations;
using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Models;

public class RegisterViewModel
{
    [Required, Display(Name = "Nombre completo"), StringLength(100)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), MinLength(6)]
    public string Contrasena { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarContrasena { get; set; } = string.Empty;

    [Required]
    public RolUsuario Rol { get; set; } = RolUsuario.Estudiante;
}
