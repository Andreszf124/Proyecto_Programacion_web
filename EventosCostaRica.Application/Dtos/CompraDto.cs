using System.ComponentModel.DataAnnotations;

namespace EventosCostaRica.Application.Dtos
{
    public class CompraDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "El evento no es válido.")]
        public int Fkevento { get; set; }

        [Required(ErrorMessage = "Debe seleccionar al menos un asiento.")]
        [MinLength(1, ErrorMessage = "Debe seleccionar al menos un asiento.")]
        public List<string> Asientos { get; set; } = new List<string>();
    }
}
