using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Infrastructure.ApiEventos;

namespace EventosCostaRica.test
{
    public class ConsultaEventoServicioTest
    {
        private readonly Mock<IConsultaEventosAPI> _apiMock = new();
        private readonly Mock<IEventoServicio> _eventoServicioMock = new();
        private readonly ConsultaEventoServicio _servicio;

        public ConsultaEventoServicioTest()
        {
            _servicio = new ConsultaEventoServicio(_apiMock.Object, _eventoServicioMock.Object, MapperFactory.Crear(), NullLogger<ConsultaEventoServicio>.Instance);
        }

        [Fact]
        public async Task ObtenerProximos_ApiResponde_RetornaEventosDeLaApi()
        {
            var eventos = new List<EventoConsultaResult>
            {
                new() { Id = 1, Nombre = "Noche de jazz", Fecha = new DateTime(2027, 1, 23, 20, 0, 0), Precio = 15000, BoletosVendidos = 100, Capacidad = 100 }
            };
            _apiMock.Setup(a => a.ObtenerProximosAsync(It.IsAny<CancellationToken>())).ReturnsAsync(eventos);

            var resultado = await _servicio.ObtenerProximosEventosAsync();

            var evento = Assert.Single(resultado);
            Assert.Equal("Noche de jazz", evento.Nombre);
            Assert.Equal(15000, evento.Precio);
            Assert.True(evento.Vendido);
            _eventoServicioMock.Verify(s => s.ObtenerProximosEventosAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ObtenerProximos_ApiNoResponde_RetornaEventosLocales()
        {
            _apiMock.Setup(a => a.ObtenerProximosAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new HttpRequestException("Sin conexión"));
            _eventoServicioMock.Setup(s => s.ObtenerProximosEventosAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<EventoDto> { new() { Id = 2, Nombre = "Cata de café" } });

            var resultado = await _servicio.ObtenerProximosEventosAsync();

            Assert.Equal("Cata de café", Assert.Single(resultado).Nombre);
        }

        [Fact]
        public async Task ObtenerProximos_ApiTardaDemasiado_RetornaEventosLocales()
        {
            _apiMock.Setup(a => a.ObtenerProximosAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new TaskCanceledException());
            _eventoServicioMock.Setup(s => s.ObtenerProximosEventosAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<EventoDto> { new() { Id = 2, Nombre = "Cata de café" } });

            var resultado = await _servicio.ObtenerProximosEventosAsync();

            Assert.Single(resultado);
        }
    }
}
