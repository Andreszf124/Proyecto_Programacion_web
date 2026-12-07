using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.Application.Services
{
    public class ReporteServicio : IReporteServicio
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly AutoMapper.IMapper _mapper;
        private readonly IGeneradorCsv _generadorCsv;

        public ReporteServicio(IEventoRepository eventoRepository, AutoMapper.IMapper mapper, IGeneradorCsv generadorCsv)
        {
            _eventoRepository = eventoRepository;
            _mapper = mapper;
            _generadorCsv = generadorCsv;
        }

        public async Task<List<ReporteVentaDto>> ObtenerVentasPorEventoAsync(CancellationToken cancellationToken = default)
        {
            var eventos = await _eventoRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<ReporteVentaDto>>(eventos);
        }

        public async Task<string> GenerarCsvVentasAsync(CancellationToken cancellationToken = default)
        {
            var ventas = await ObtenerVentasPorEventoAsync(cancellationToken);
            return _generadorCsv.GenerarVentas(ventas);
        }
    }
}
