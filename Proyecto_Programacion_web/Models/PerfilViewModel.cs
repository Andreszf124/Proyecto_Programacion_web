using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Models;

public class PerfilViewModel
{
    [Required, Display(Name = "Nombre completo")] public string NombreCompleto { get; set; } = string.Empty;
    [EmailAddress] public string Correo { get; set; } = string.Empty;
    [MaxLength(30)] public string? Telefono { get; set; }
    [MaxLength(300)] public string? Objetivo { get; set; }
    [MaxLength(500)] public string? Informacion { get; set; }
}
