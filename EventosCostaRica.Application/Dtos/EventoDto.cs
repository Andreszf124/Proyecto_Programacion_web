using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EventosCostaRica.Application.Dtos
{
    public class EventoDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede tener más de 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(1000, ErrorMessage = "La descripción no puede tener más de 1000 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El lugar es obligatorio.")]
        [StringLength(150, ErrorMessage = "El lugar no puede tener más de 150 caracteres.")]
        public string Lugar { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha del evento es obligatoria.")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0, 1000000, ErrorMessage = "El precio debe estar entre ₡0 y ₡1 000 000.")]
        public decimal? Precio { get; set; }

        [Required(ErrorMessage = "El banner es obligatorio.")]
        [StringLength(500, ErrorMessage = "La dirección del banner no puede tener más de 500 caracteres.")]
        [RegularExpression(@"^(https?://|/).+", ErrorMessage = "El banner debe ser una dirección que empiece con http(s):// o con /.")]
        public string Banner { get; set; } = string.Empty;

        [BindNever]
        public int BoletosVendidos { get; set; }

        [BindNever]
        public int Capacidad { get; set; }

        public int AsientosDisponibles => Capacidad - BoletosVendidos;

        public bool Vendido => Capacidad > 0 && BoletosVendidos >= Capacidad;
    }
}
