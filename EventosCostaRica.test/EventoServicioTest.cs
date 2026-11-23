using Moq;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.test
{
    public class EventoServicioTest
    {
        private readonly Mock<IEventoRepository> _repositorioMock = new();
        private readonly EventoServicio _servicio;

        public EventoServicioTest()
        {
            _servicio = new EventoServicio(_repositorioMock.Object, MapperFactory.Crear());
        }

        private static EventoDto CrearEventoDto(int diasHastaEvento = 10) => new()
        {
            Nombre = "Noche de jazz",
            Descripcion = "Concierto",
            Lugar = "Teatro Nacional",
            Fecha = DateTime.Now.AddDays(diasHastaEvento),
            Precio = 15000,
            Banner = "/img/eventos/jazz.svg"
        };

        [Fact]
        public async Task CrearEvento_DatosValidos_RetornaCorrecto()
        {
            _repositorioMock.Setup(r => r.CreateAsync(It.IsAny<Evento>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var resultado = await _servicio.CrearEventoAsync(CrearEventoDto());

            Assert.True(resultado.EsCorrecto);
            Assert.Equal("Noche de jazz", resultado.Dato!.Nombre);
        }

        [Fact]
        public async Task CrearEvento_FechaPasada_RetornaError400()
        {
            var resultado = await _servicio.CrearEventoAsync(CrearEventoDto(diasHastaEvento: -1));

            Assert.False(resultado.EsCorrecto);
            Assert.Equal(400, resultado.Codigo);
            _repositorioMock.Verify(r => r.CreateAsync(It.IsAny<Evento>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task CrearEvento_Duplicado_RetornaError400()
        {
            _repositorioMock.Setup(r => r.ExisteEventoAsync(It.IsAny<string>(), It.IsAny<DateTime>(), 0, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var resultado = await _servicio.CrearEventoAsync(CrearEventoDto());

            Assert.False(resultado.EsCorrecto);
            Assert.Contains("Ya existe", resultado.Mensaje);
        }

        [Fact]
        public async Task EliminarEvento_ConBoletosVendidos_RetornaError()
        {
            var evento = new Evento { Id = 3, Nombre = "Feria", Fecha = DateTime.Now.AddDays(5) };
            evento.Boletos.Add(new Boleto { Fila = "A", Numero = 1 });
            _repositorioMock.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(evento);

            var resultado = await _servicio.EliminarEventoAsync(3);

            Assert.False(resultado.EsCorrecto);
            _repositorioMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ObtenerEventoPorId_CalculaDisponibilidad()
        {
            var evento = new Evento { Id = 1, Nombre = "Jazz", Fecha = DateTime.Now.AddDays(5) };
            evento.Boletos.Add(new Boleto { Fila = "A", Numero = 1 });
            _repositorioMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(evento);

            var resultado = await _servicio.ObtenerEventoPorIdAsync(1);

            Assert.NotNull(resultado);
            Assert.Equal(1, resultado.BoletosVendidos);
            Assert.Equal(99, resultado.AsientosDisponibles);
            Assert.False(resultado.Vendido);
        }
    }
}
