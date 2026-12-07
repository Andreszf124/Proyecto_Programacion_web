using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Repository;

namespace EventosCostaRica.Application.Services
{
    public class EventoServicio : IEventoServicio
    {
        private readonly IEventoRepository _eventoRepository;
        private readonly AutoMapper.IMapper _mapper;
        private readonly IReloj _reloj;

        public EventoServicio(IEventoRepository eventoRepository, AutoMapper.IMapper mapper, IReloj reloj)
        {
            _eventoRepository = eventoRepository;
            _mapper = mapper;
            _reloj = reloj;
        }

        public async Task<List<EventoDto>> ObtenerEventosAsync(CancellationToken cancellationToken = default)
        {
            var eventos = await _eventoRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<List<EventoDto>>(eventos);
        }

        public async Task<List<EventoDto>> ObtenerProximosEventosAsync(CancellationToken cancellationToken = default)
        {
            var eventos = await _eventoRepository.ObtenerProximosAsync(cancellationToken);
            return _mapper.Map<List<EventoDto>>(eventos);
        }

        public async Task<List<EventoDto>> BuscarProximosEventosAsync(FiltroEventosDto filtro, CancellationToken cancellationToken = default)
        {
            var eventos = await ObtenerProximosEventosAsync(cancellationToken);
            var texto = filtro.Texto?.Trim() ?? string.Empty;

            return eventos
                .Where(e => texto.Length == 0
                    || e.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
                    || e.Lugar.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .Where(e => filtro.Desde is null || e.Fecha!.Value.Date >= filtro.Desde.Value.Date)
                .Where(e => filtro.Hasta is null || e.Fecha!.Value.Date <= filtro.Hasta.Value.Date)
                .Where(e => !filtro.SoloDisponibles || !e.Vendido)
                .ToList();
        }

        public async Task<EventoDto?> ObtenerEventoPorIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var evento = await _eventoRepository.GetByIdAsync(id, cancellationToken);
            return _mapper.Map<EventoDto?>(evento);
        }

        public async Task<Respuesta<EventoDto>> CrearEventoAsync(EventoDto evento, CancellationToken cancellationToken = default)
        {
            var eventoEntity = _mapper.Map<Evento>(evento);

            var mensajeError = await ValidarEventoAsync(eventoEntity, cancellationToken);
            if (mensajeError != string.Empty)
            {
                return Respuesta<EventoDto>.Error(mensajeError, 400);
            }

            if (!await _eventoRepository.CreateAsync(eventoEntity, cancellationToken))
            {
                return Respuesta<EventoDto>.Error("No se pudo crear el evento.", 500);
            }

            return new Respuesta<EventoDto>
            {
                Mensaje = "Evento creado correctamente.",
                Dato = _mapper.Map<EventoDto>(eventoEntity)
            };
        }

        public async Task<Respuesta<EventoDto>> ActualizarEventoAsync(EventoDto evento, CancellationToken cancellationToken = default)
        {
            var eventoEntity = _mapper.Map<Evento>(evento);

            var mensajeError = await ValidarEventoAsync(eventoEntity, cancellationToken);
            if (mensajeError != string.Empty)
            {
                return Respuesta<EventoDto>.Error(mensajeError, 400);
            }

            if (!await _eventoRepository.UpdateAsync(eventoEntity, cancellationToken))
            {
                return Respuesta<EventoDto>.Error("El evento que intenta actualizar no existe.", 404);
            }

            return new Respuesta<EventoDto>
            {
                Mensaje = "Evento actualizado correctamente.",
                Dato = _mapper.Map<EventoDto>(eventoEntity)
            };
        }

        public async Task<Respuesta<EventoDto>> EliminarEventoAsync(int id, CancellationToken cancellationToken = default)
        {
            var evento = await _eventoRepository.GetByIdAsync(id, cancellationToken);

            if (evento is null)
            {
                return Respuesta<EventoDto>.Error("El evento que intenta eliminar no existe.", 404);
            }

            if (evento.Boletos.Count > 0)
            {
                return Respuesta<EventoDto>.Error("No se puede eliminar un evento que ya tiene boletos vendidos.", 400);
            }

            if (!await _eventoRepository.DeleteAsync(id, cancellationToken))
            {
                return Respuesta<EventoDto>.Error("No se pudo eliminar el evento.", 500);
            }

            return new Respuesta<EventoDto> { Mensaje = "Evento eliminado correctamente." };
        }

        private async Task<string> ValidarEventoAsync(Evento evento, CancellationToken cancellationToken)
        {
            evento.Nombre = evento.Nombre.Trim();
            evento.Lugar = evento.Lugar.Trim();
            evento.Banner = evento.Banner.Trim();

            if (!evento.ValidarReglaNegocioFechaFutura(_reloj.Ahora))
            {
                return "La fecha del evento debe ser posterior a la fecha y hora actual.";
            }

            if (!evento.ValidarReglaNegocioPrecio())
            {
                return "El precio no puede ser negativo.";
            }

            if (await _eventoRepository.ExisteEventoAsync(evento.Nombre, evento.Fecha, evento.Id, cancellationToken))
            {
                return "Ya existe un evento con ese nombre en la misma fecha y hora.";
            }

            return string.Empty;
        }
    }
}
