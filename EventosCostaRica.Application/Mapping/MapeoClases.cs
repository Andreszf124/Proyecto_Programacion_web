using AutoMapper;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.ApiEventos;

namespace EventosCostaRica.Application.Mapping
{
    public class MapeoClases : Profile
    {
        public MapeoClases()
        {
            CreateMap<Rol, RolDto>().ReverseMap();

            CreateMap<Usuario, UsuarioDto>()
                .ForMember(destino => destino.Contrasena, opciones => opciones.Ignore())
                .ForMember(destino => destino.Rol, opciones => opciones.MapFrom(origen => origen.FkrolNavigation != null ? origen.FkrolNavigation.Nombre : string.Empty));

            CreateMap<UsuarioDto, Usuario>()
                .ForMember(destino => destino.Contrasena, opciones => opciones.Ignore())
                .ForMember(destino => destino.FkrolNavigation, opciones => opciones.Ignore())
                .ForMember(destino => destino.Boletos, opciones => opciones.Ignore())
                .ForMember(destino => destino.FechaCreacion, opciones => opciones.Ignore());

            CreateMap<Evento, EventoDto>()
                .ForMember(destino => destino.BoletosVendidos, opciones => opciones.MapFrom(origen => origen.Boletos.Count))
                .ForMember(destino => destino.Capacidad, opciones => opciones.MapFrom(origen => Evento.Capacidad));

            CreateMap<EventoDto, Evento>()
                .ForMember(destino => destino.Boletos, opciones => opciones.Ignore())
                .ForMember(destino => destino.FechaCreacion, opciones => opciones.Ignore());

            CreateMap<EventoConsultaResult, EventoDto>();

            CreateMap<Evento, ReporteVentaDto>()
                .ForMember(destino => destino.IdEvento, opciones => opciones.MapFrom(origen => origen.Id))
                .ForMember(destino => destino.NombreEvento, opciones => opciones.MapFrom(origen => origen.Nombre))
                .ForMember(destino => destino.BoletosVendidos, opciones => opciones.MapFrom(origen => origen.Boletos.Count))
                .ForMember(destino => destino.Capacidad, opciones => opciones.MapFrom(origen => Evento.Capacidad));
        }
    }
}
