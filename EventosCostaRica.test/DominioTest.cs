using EventosCostaRica.Domain;

namespace EventosCostaRica.test
{
    public class DominioTest
    {
        [Theory]
        [InlineData("A1", true)]
        [InlineData("J10", true)]
        [InlineData("K1", false)]
        [InlineData("A11", false)]
        [InlineData("B0", false)]
        public void Boleto_ValidarAsiento_RetornaResultadoEsperado(string codigo, bool esperado)
        {
            var boleto = Boleto.DesdeCodigo(codigo);

            Assert.NotNull(boleto);
            Assert.Equal(esperado, boleto.ValidarReglaNegocioAsientoValido());
        }

        [Theory]
        [InlineData("")]
        [InlineData("A")]
        [InlineData("AX")]
        public void Boleto_DesdeCodigoInvalido_RetornaNull(string codigo)
        {
            Assert.Null(Boleto.DesdeCodigo(codigo));
        }

        [Fact]
        public void Boleto_CodigoAsiento_UneFilaYNumero()
        {
            var boleto = new Boleto { Fila = "C", Numero = 7 };

            Assert.Equal("C7", boleto.CodigoAsiento());
        }

        [Fact]
        public void Evento_FechaPasada_NoEsValida()
        {
            var ahora = new DateTime(2027, 3, 1, 12, 0, 0);
            var evento = new Evento { Fecha = ahora.AddDays(-1) };

            Assert.False(evento.ValidarReglaNegocioFechaFutura(ahora));
        }

        [Fact]
        public void Evento_ConCienBoletos_EstaVendido()
        {
            var evento = new Evento();

            Assert.True(evento.EstaVendido(Evento.Capacidad));
            Assert.False(evento.EstaVendido(Evento.Capacidad - 1));
        }

        [Theory]
        [InlineData("Clave1234", true)]
        [InlineData("corta1", false)]
        [InlineData("SoloLetras", false)]
        [InlineData("12345678", false)]
        [InlineData("Clave1234Clave1234Clave1234Clave1234Clave1234Clave1", false)]
        public void Usuario_ContrasenaSegura_RetornaResultadoEsperado(string contrasena, bool esperado)
        {
            Assert.Equal(esperado, Usuario.ValidarReglaNegocioContrasenaSegura(contrasena));
        }
    }
}
