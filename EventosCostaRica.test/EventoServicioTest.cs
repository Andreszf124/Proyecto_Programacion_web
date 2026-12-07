using Moq;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.test
{
    public class EventoServicioTest
    {
        private static readonly DateTime Ahora = new(2027, 3, 1, 12, 0, 0);

        private readonly Mock<IEventoRepository> _repositorioMock = new();
        private readonly Mock<IReloj> _relojMock = new();
        private readonly EventoServicio _servicio;

        public EventoServicioTest()
        {
            _relojMock.Setup(r => r.Ahora).Returns(Ahora);
            _servicio = new EventoServicio(_repositorioMock.Object, MapperFactory.Crear(), _relojMock.Object);
        }

        private static EventoDto CrearEventoDto(int diasHastaEvento = 10) => new()
        {
            Nombre = "Noche de jazz",
            Descripcion = "Concierto",
            Lugar = "Teatro Nacional",
            Fecha = Ahora.AddDays(diasHastaEvento),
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
        public async Task CrearEvento_UsaLaHoraDelReloj()
        {
            _repositorioMock.Setup(r => r.CreateAsync(It.IsAny<Evento>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
            var evento = CrearEventoDto();
            evento.Fecha = Ahora.AddHours(1);

            var antesDelEvento = await _servicio.CrearEventoAsync(evento);
            _relojMock.Setup(r => r.Ahora).Returns(Ahora.AddHours(2));
            var despuesDelEvento = await _servicio.CrearEventoAsync(evento);

            Assert.True(antesDelEvento.EsCorrecto);
            Assert.False(despuesDelEvento.EsCorrecto);
        }

        [Theory]
        [InlineData("teatro", null, null, false, "Noche de jazz")]
        [InlineData(null, 10, null, false, "Cata de café")]
        [InlineData(null, null, 10, false, "Noche de jazz")]
        [InlineData(null, null, null, true, "Noche de jazz")]
        public async Task BuscarProximosEventos_AplicaLosFiltros(string? texto, int? diasDesde, int? diasHasta, bool soloDisponibles, string esperado)
        {
            var jazz = new Evento { Id = 1, Nombre = "Noche de jazz", Lugar = "Teatro Nacional", Fecha = Ahora.AddDays(5) };
            var cata = new Evento { Id = 2, Nombre = "Cata de café", Lugar = "Finca La Altura", Fecha = Ahora.AddDays(20) };
            foreach (var numero in Enumerable.Range(0, Evento.Capacidad))
            {
                cata.Boletos.Add(new Boleto { Fila = Boleto.FilasValidas[numero / 10].ToString(), Numero = numero % 10 + 1 });
            }
            _repositorioMock.Setup(r => r.ObtenerProximosAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Evento> { jazz, cata });

            var filtro = new FiltroEventosDto
            {
                Texto = texto,
                Desde = diasDesde is null ? null : Ahora.AddDays(diasDesde.Value),
                Hasta = diasHasta is null ? null : Ahora.AddDays(diasHasta.Value),
                SoloDisponibles = soloDisponibles
            };
            var resultado = await _servicio.BuscarProximosEventosAsync(filtro);

            Assert.Equal(esperado, Assert.Single(resultado).Nombre);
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
            var evento = new Evento { Id = 3, Nombre = "Feria", Fecha = Ahora.AddDays(5) };
            evento.Boletos.Add(new Boleto { Fila = "A", Numero = 1 });
            _repositorioMock.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(evento);

            var resultado = await _servicio.EliminarEventoAsync(3);

            Assert.False(resultado.EsCorrecto);
            _repositorioMock.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ObtenerEventoPorId_CalculaDisponibilidad()
        {
            var evento = new Evento { Id = 1, Nombre = "Jazz", Fecha = Ahora.AddDays(5) };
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
