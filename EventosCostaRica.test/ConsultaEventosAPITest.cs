using System.Net;
using System.Text;
using EventosCostaRica.Infrastructure.ApiEventos;

namespace EventosCostaRica.test
{
    public class ConsultaEventosAPITest
    {
        private static ConsultaEventosAPI CrearApi(Func<CancellationToken, Task<HttpResponseMessage>> respuesta, double segundosTimeout = 5)
        {
            var cliente = new HttpClient(new ManejadorFalso(respuesta))
            {
                BaseAddress = new Uri("http://localhost:5091/"),
                Timeout = TimeSpan.FromSeconds(segundosTimeout)
            };

            return new ConsultaEventosAPI(cliente);
        }

        private static async Task<HttpResponseMessage> EsperarSinFin(CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [Fact]
        public async Task ObtenerProximos_RespuestaCorrecta_RetornaEventos()
        {
            var api = CrearApi(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("[{\"id\":1,\"nombre\":\"Noche de jazz\"}]", Encoding.UTF8, "application/json")
            }));

            var eventos = await api.ObtenerProximosAsync();

            Assert.Equal("Noche de jazz", Assert.Single(eventos).Nombre);
        }

        [Fact]
        public async Task ObtenerProximos_SinConexion_LanzaApiConsultaException()
        {
            var api = CrearApi(_ => throw new HttpRequestException("Conexión rechazada"));

            var excepcion = await Assert.ThrowsAsync<ApiConsultaException>(() => api.ObtenerProximosAsync());

            Assert.IsType<HttpRequestException>(excepcion.InnerException);
        }

        [Fact]
        public async Task ObtenerProximos_ErrorDelServidor_LanzaApiConsultaException()
        {
            var api = CrearApi(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)));

            await Assert.ThrowsAsync<ApiConsultaException>(() => api.ObtenerProximosAsync());
        }

        [Fact]
        public async Task ObtenerProximos_TardaDemasiado_LanzaApiConsultaException()
        {
            var api = CrearApi(EsperarSinFin, segundosTimeout: 0.1);

            await Assert.ThrowsAsync<ApiConsultaException>(() => api.ObtenerProximosAsync());
        }

        [Fact]
        public async Task ObtenerProximos_UsuarioCancela_NoLanzaApiConsultaException()
        {
            using var cancelacion = new CancellationTokenSource();
            cancelacion.Cancel();
            var api = CrearApi(EsperarSinFin);

            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => api.ObtenerProximosAsync(cancelacion.Token));
        }

        private class ManejadorFalso : HttpMessageHandler
        {
            private readonly Func<CancellationToken, Task<HttpResponseMessage>> _respuesta;

            public ManejadorFalso(Func<CancellationToken, Task<HttpResponseMessage>> respuesta)
            {
                _respuesta = respuesta;
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                return _respuesta(cancellationToken);
            }
        }
    }
}
