using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;

namespace EventosCostaRica.ApiConsulta.Endpoints;

public static class ConsultaEventosEndpoints
{
    public static IEndpointRouteBuilder MapConsultaEventosEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var grupo = endpoints.MapGroup("/api/consulta/eventos").WithTags("Eventos");

        grupo.MapGet("/proximos", ObtenerProximosEventos)
            .WithName("ObtenerProximosEventos")
            .WithSummary("Obtiene los próximos eventos ordenados por fecha")
            .Produces<List<EventoDto>>(StatusCodes.Status200OK);

        grupo.MapGet("/{id:int}", ObtenerEvento)
            .WithName("ObtenerEvento")
            .WithSummary("Obtiene el detalle de un evento")
            .Produces<EventoDto>(StatusCodes.Status200OK)
            .Produces<string>(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static async Task<IResult> ObtenerProximosEventos(IEventoServicio servicio, CancellationToken cancellationToken)
    {
        return Results.Ok(await servicio.ObtenerProximosEventosAsync(cancellationToken));
    }

    private static async Task<IResult> ObtenerEvento(int id, IEventoServicio servicio, CancellationToken cancellationToken)
    {
        var evento = await servicio.ObtenerEventoPorIdAsync(id, cancellationToken);

        if (evento is null)
        {
            return Results.NotFound($"No existe el evento {id}.");
        }

        return Results.Ok(evento);
    }
}
