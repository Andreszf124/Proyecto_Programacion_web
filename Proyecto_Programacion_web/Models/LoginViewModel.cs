using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Models;

public class LoginViewModel
{
    [Required] public string Correo { get; set; } = string.Empty;
    [Required, DataType(DataType.Password)] public string Contrasena { get; set; } = string.Empty;
}
