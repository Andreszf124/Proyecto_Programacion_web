using Moq;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.test
{
    public class BoletoServicioTest
    {
        private readonly Mock<IBoletoRepository> _boletoRepositoryMock = new();
        private static readonly DateTime Ahora = new(2027, 3, 1, 12, 0, 0);

        private readonly Mock<IEventoRepository> _eventoRepositoryMock = new();
        private readonly Mock<IReloj> _relojMock = new();
        private readonly BoletoServicio _servicio;

        public BoletoServicioTest()
        {
            _relojMock.Setup(r => r.Ahora).Returns(Ahora);
            _servicio = new BoletoServicio(_boletoRepositoryMock.Object, _eventoRepositoryMock.Object, _relojMock.Object);
        }

        private void ConfigurarEvento(Evento evento)
        {
            _eventoRepositoryMock.Setup(r => r.GetByIdAsync(evento.Id, It.IsAny<CancellationToken>())).ReturnsAsync(evento);
        }

        private static Evento CrearEvento(int diasHastaEvento = 10) => new()
        {
            Id = 1,
            Nombre = "Concierto",
            Lugar = "San José",
            Fecha = Ahora.AddDays(diasHastaEvento),
            Precio = 10000
        };

        [Fact]
        public async Task ComprarBoletos_AsientosLibres_CreaBoletos()
        {
            ConfigurarEvento(CrearEvento());
            _boletoRepositoryMock.Setup(r => r.CrearBoletosAsync(It.IsAny<List<Boleto>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var resultado = await _servicio.ComprarBoletosAsync(new CompraDto { Fkevento = 1, Asientos = new List<string> { "a1", "B2" } }, 5);

            Assert.True(resultado.EsCorrecto);
            Assert.Equal(new List<string> { "A1", "B2" }, resultado.Dato);
            _boletoRepositoryMock.Verify(r => r.CrearBoletosAsync(
                It.Is<List<Boleto>>(b => b.Count == 2 && b.All(x => x.Fkusuario == 5 && x.Fkevento == 1)),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ComprarBoletos_AsientoYaVendido_RetornaError()
        {
            var evento = CrearEvento();
            evento.Boletos.Add(new Boleto { Fila = "A", Numero = 1 });
            ConfigurarEvento(evento);

            var resultado = await _servicio.ComprarBoletosAsync(new CompraDto { Fkevento = 1, Asientos = new List<string> { "A1" } }, 5);

            Assert.False(resultado.EsCorrecto);
            Assert.Equal(400, resultado.Codigo);
            _boletoRepositoryMock.Verify(r => r.CrearBoletosAsync(It.IsAny<List<Boleto>>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task ComprarBoletos_EventoPasado_RetornaError()
        {
            ConfigurarEvento(CrearEvento(diasHastaEvento: -2));

            var resultado = await _servicio.ComprarBoletosAsync(new CompraDto { Fkevento = 1, Asientos = new List<string> { "A1" } }, 5);

            Assert.False(resultado.EsCorrecto);
        }

        [Fact]
        public async Task ComprarBoletos_AsientoFueraDelMapa_RetornaError()
        {
            ConfigurarEvento(CrearEvento());

            var resultado = await _servicio.ComprarBoletosAsync(new CompraDto { Fkevento = 1, Asientos = new List<string> { "Z9" } }, 5);

            Assert.False(resultado.EsCorrecto);
            Assert.Contains("Z9", resultado.Mensaje);
        }

        [Fact]
        public async Task ComprarBoletos_MasDelMaximo_RetornaError()
        {
            ConfigurarEvento(CrearEvento());
            var asientos = Enumerable.Range(1, 10).Select(n => "A" + n).Append("B1").ToList();

            var resultado = await _servicio.ComprarBoletosAsync(new CompraDto { Fkevento = 1, Asientos = asientos }, 5);

            Assert.False(resultado.EsCorrecto);
        }

        [Fact]
        public async Task ComprarBoletos_EventoNoExiste_Retorna404()
        {
            _eventoRepositoryMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Evento?)null);

            var resultado = await _servicio.ComprarBoletosAsync(new CompraDto { Fkevento = 99, Asientos = new List<string> { "A1" } }, 5);

            Assert.Equal(404, resultado.Codigo);
        }

        [Fact]
        public async Task ObtenerMisBoletos_AgrupaPorEvento()
        {
            // Cada boleto trae su propia instancia del evento, igual que una consulta AsNoTracking
            _boletoRepositoryMock.Setup(r => r.ObtenerPorUsuarioAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Boleto>
            {
                new() { Fkevento = 1, Fila = "A", Numero = 1, FkeventoNavigation = CrearEvento() },
                new() { Fkevento = 1, Fila = "A", Numero = 2, FkeventoNavigation = CrearEvento() }
            });

            var resultado = await _servicio.ObtenerMisBoletosAsync(5);

            Assert.Single(resultado);
            Assert.Equal(new List<string> { "A1", "A2" }, resultado[0].Asientos);
            Assert.Equal(20000, resultado[0].Total);
        }
    }
}
