using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Infrastructure.ApiEventos;
using Microsoft.Extensions.Logging;

namespace EventosCostaRica.Application.Services
{
    public class ConsultaEventoServicio : IConsultaEventoServicio
    {
        private readonly IConsultaEventosAPI _consultaEventosAPI;
        private readonly IEventoServicio _eventoServicio;
        private readonly AutoMapper.IMapper _mapper;
        private readonly ILogger<ConsultaEventoServicio> _logger;

        public ConsultaEventoServicio(IConsultaEventosAPI consultaEventosAPI, IEventoServicio eventoServicio, AutoMapper.IMapper mapper, ILogger<ConsultaEventoServicio> logger)
        {
            _consultaEventosAPI = consultaEventosAPI;
            _eventoServicio = eventoServicio;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<EventoDto>> ObtenerProximosEventosAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var eventos = await _consultaEventosAPI.ObtenerProximosAsync(cancellationToken);
                return _mapper.Map<List<EventoDto>>(eventos);
            }
            catch (Exception ex) when (ex is HttpRequestException || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
            {
                // Si la API de consulta no responde, los eventos se leen directo de la base de datos
                _logger.LogWarning(ex, "La API de consulta de eventos no respondió, se usan los datos locales.");
                return await _eventoServicio.ObtenerProximosEventosAsync(cancellationToken);
            }
        }
    }
}
