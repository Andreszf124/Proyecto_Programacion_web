using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.Application.Services
{
    public class BoletoServicio : IBoletoServicio
    {
        private readonly IBoletoRepository _boletoRepository;
        private readonly IEventoRepository _eventoRepository;
        private readonly IReloj _reloj;

        public BoletoServicio(IBoletoRepository boletoRepository, IEventoRepository eventoRepository, IReloj reloj)
        {
            _boletoRepository = boletoRepository;
            _eventoRepository = eventoRepository;
            _reloj = reloj;
        }

        public async Task<List<string>> ObtenerAsientosOcupadosAsync(int idEvento, CancellationToken cancellationToken = default)
        {
            var boletos = await _boletoRepository.ObtenerPorEventoAsync(idEvento, cancellationToken);
            return boletos.Select(b => b.CodigoAsiento()).ToList();
        }

        public async Task<List<MisBoletosDto>> ObtenerMisBoletosAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            var boletos = await _boletoRepository.ObtenerPorUsuarioAsync(idUsuario, cancellationToken);

            return boletos
                .GroupBy(b => b.Fkevento)
                .Select(grupo =>
                {
                    var evento = grupo.First().FkeventoNavigation;

                    return new MisBoletosDto
                    {
                        IdEvento = grupo.Key,
                        NombreEvento = evento.Nombre,
                        Lugar = evento.Lugar,
                        Fecha = evento.Fecha,
                        Precio = evento.Precio,
                        Asientos = grupo.Select(b => b.CodigoAsiento()).ToList()
                    };
                })
                .OrderBy(m => m.Fecha)
                .ToList();
        }

        public async Task<Respuesta<List<string>>> ComprarBoletosAsync(CompraDto compra, int idUsuario, CancellationToken cancellationToken = default)
        {
            var evento = await _eventoRepository.GetByIdAsync(compra.Fkevento, cancellationToken);

            if (evento is null)
            {
                return Respuesta<List<string>>.Error("El evento seleccionado no existe.", 404);
            }

            if (!evento.ValidarReglaNegocioFechaFutura(_reloj.Ahora))
            {
                return Respuesta<List<string>>.Error("Este evento ya se realizó, no se pueden comprar boletos.", 400);
            }

            if (evento.EstaVendido(evento.Boletos.Count))
            {
                return Respuesta<List<string>>.Error("El evento está vendido, ya no hay asientos disponibles.", 400);
            }

            var codigos = compra.Asientos.Select(a => a.Trim().ToUpper()).Distinct().ToList();

            if (codigos.Count == 0)
            {
                return Respuesta<List<string>>.Error("Debe seleccionar al menos un asiento.", 400);
            }

            if (codigos.Count > Boleto.MaximoPorCompra)
            {
                return Respuesta<List<string>>.Error($"Puede comprar como máximo {Boleto.MaximoPorCompra} asientos por compra.", 400);
            }

            var boletos = new List<Boleto>();

            foreach (var codigo in codigos)
            {
                var boleto = Boleto.DesdeCodigo(codigo);

                if (boleto is null || !boleto.ValidarReglaNegocioAsientoValido())
                {
                    return Respuesta<List<string>>.Error($"El asiento {codigo} no es válido.", 400);
                }

                boleto.Fkevento = evento.Id;
                boleto.Fkusuario = idUsuario;
                boletos.Add(boleto);
            }

            var ocupados = evento.Boletos.Select(b => b.CodigoAsiento()).ToList();
            var repetidos = codigos.Where(c => ocupados.Contains(c)).ToList();

            if (repetidos.Count > 0)
            {
                return Respuesta<List<string>>.Error($"Estos asientos ya fueron vendidos: {string.Join(", ", repetidos)}.", 400);
            }

            if (!await _boletoRepository.CrearBoletosAsync(boletos, cancellationToken))
            {
                return Respuesta<List<string>>.Error("No se pudo completar la compra.", 500);
            }

            return new Respuesta<List<string>>
            {
                Mensaje = $"Compra realizada: {codigos.Count} boleto(s) para {evento.Nombre}.",
                Dato = codigos
            };
        }
    }
}
