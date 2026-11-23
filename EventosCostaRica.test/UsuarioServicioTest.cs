using Moq;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.test
{
    public class UsuarioServicioTest
    {
        private readonly Mock<IUsuarioRepository> _usuarioRepositoryMock = new();
        private readonly Mock<IRolRepository> _rolRepositoryMock = new();
        private readonly UsuarioServicio _servicio;

        public UsuarioServicioTest()
        {
            _servicio = new UsuarioServicio(_usuarioRepositoryMock.Object, _rolRepositoryMock.Object, MapperFactory.Crear());
            _rolRepositoryMock.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(new Rol { Id = 2, Nombre = Rol.Cliente });
        }

        private static UsuarioDto CrearUsuarioDto(string contrasena = "Clave1234") => new()
        {
            Nombre = "Ana Mora",
            Correo = "  ANA@Correo.com ",
            Contrasena = contrasena,
            Fkrol = 2
        };

        [Fact]
        public async Task CrearUsuario_DatosValidos_GuardaContrasenaCifradaYCorreoNormalizado()
        {
            _usuarioRepositoryMock.Setup(r => r.CreateAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var resultado = await _servicio.CrearUsuarioAsync(CrearUsuarioDto());

            Assert.True(resultado.EsCorrecto);
            _usuarioRepositoryMock.Verify(r => r.CreateAsync(
                It.Is<Usuario>(u => u.Correo == "ana@correo.com" && u.Contrasena != "Clave1234" && BCrypt.Net.BCrypt.Verify("Clave1234", u.Contrasena)),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CrearUsuario_CorreoRepetido_RetornaError()
        {
            _usuarioRepositoryMock.Setup(r => r.ExisteCorreoAsync("ana@correo.com", 0, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var resultado = await _servicio.CrearUsuarioAsync(CrearUsuarioDto());

            Assert.False(resultado.EsCorrecto);
            Assert.Contains("correo", resultado.Mensaje);
        }

        [Fact]
        public async Task CrearUsuario_ContrasenaDebil_RetornaError()
        {
            var resultado = await _servicio.CrearUsuarioAsync(CrearUsuarioDto("123"));

            Assert.False(resultado.EsCorrecto);
            _usuarioRepositoryMock.Verify(r => r.CreateAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task IniciarSesion_ContrasenaIncorrecta_Retorna401()
        {
            var usuario = new Usuario { Id = 1, Correo = "ana@correo.com", Contrasena = BCrypt.Net.BCrypt.HashPassword("Clave1234") };
            _usuarioRepositoryMock.Setup(r => r.ObtenerPorCorreoAsync("ana@correo.com", It.IsAny<CancellationToken>())).ReturnsAsync(usuario);

            var resultado = await _servicio.IniciarSesionAsync(new LoginDto { Correo = "ana@correo.com", Contrasena = "Otra1234" });

            Assert.False(resultado.EsCorrecto);
            Assert.Equal(401, resultado.Codigo);
        }

        [Fact]
        public async Task IniciarSesion_DatosCorrectos_RetornaUsuarioConRol()
        {
            var usuario = new Usuario
            {
                Id = 1,
                Nombre = "Ana",
                Correo = "ana@correo.com",
                Contrasena = BCrypt.Net.BCrypt.HashPassword("Clave1234"),
                FkrolNavigation = new Rol { Id = 1, Nombre = Rol.Administrador }
            };
            _usuarioRepositoryMock.Setup(r => r.ObtenerPorCorreoAsync("ana@correo.com", It.IsAny<CancellationToken>())).ReturnsAsync(usuario);

            var resultado = await _servicio.IniciarSesionAsync(new LoginDto { Correo = "ANA@correo.com", Contrasena = "Clave1234" });

            Assert.True(resultado.EsCorrecto);
            Assert.Equal(Rol.Administrador, resultado.Dato!.Rol);
        }

        [Fact]
        public async Task EliminarUsuario_PropioUsuario_RetornaError()
        {
            var resultado = await _servicio.EliminarUsuarioAsync(4, 4);

            Assert.False(resultado.EsCorrecto);
            _usuarioRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ActualizarUsuario_SinContrasena_ConservaLaActual()
        {
            var existente = new Usuario { Id = 7, Contrasena = "hash-actual" };
            _usuarioRepositoryMock.Setup(r => r.GetByIdAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(existente);
            _usuarioRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var dto = CrearUsuarioDto(contrasena: "");
            dto.Id = 7;

            var resultado = await _servicio.ActualizarUsuarioAsync(dto);

            Assert.True(resultado.EsCorrecto);
            _usuarioRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Usuario>(u => u.Contrasena == "hash-actual"), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
