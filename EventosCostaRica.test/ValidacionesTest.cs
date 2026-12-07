using System.ComponentModel.DataAnnotations;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Validaciones;

namespace EventosCostaRica.test
{
    public class ValidacionesTest
    {
        [Theory]
        [InlineData("Lucia1234", true)]
        [InlineData("SoloLetras", false)]
        [InlineData("Lu1", false)]
        public void Registro_ContrasenaSegura_AplicaLaReglaDelDominio(string contrasena, bool esValida)
        {
            var registro = new RegistroDto { Nombre = "Lucia Vargas", Correo = "lucia@correo.com", Contrasena = contrasena, ConfirmarContrasena = contrasena };
            var errores = new List<ValidationResult>();

            Validator.TryValidateObject(registro, new ValidationContext(registro), errores, true);

            Assert.Equal(esValida, errores.All(e => e.ErrorMessage != ContrasenaSeguraAttribute.Mensaje));
        }
    }
}
