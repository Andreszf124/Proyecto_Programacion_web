using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using EventosCostaRica.Application.Mapping;

namespace EventosCostaRica.test
{
    public static class MapperFactory
    {
        public static IMapper Crear()
        {
            var configuracion = new MapperConfiguration(cfg => cfg.AddProfile<MapeoClases>(), NullLoggerFactory.Instance);
            return configuracion.CreateMapper();
        }
    }
}
