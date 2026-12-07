using Microsoft.AspNetCore.Mvc;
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

        grupo.MapPost("/buscar", BuscarEventos)
            .WithName("BuscarEventos")
            .WithSummary("Busca próximos eventos por nombre o lugar, rango de fechas y disponibilidad")
            .Produces<List<EventoDto>>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);

        return endpoints;
    }

    private static async Task<IResult> ObtenerProximosEventos([FromServices] IEventoServicio servicio, CancellationToken cancellationToken)
    {
        return Results.Ok(await servicio.ObtenerProximosEventosAsync(cancellationToken));
    }

    private static async Task<IResult> ObtenerEvento(int id, [FromServices] IEventoServicio servicio, CancellationToken cancellationToken)
    {
        var evento = await servicio.ObtenerEventoPorIdAsync(id, cancellationToken);

        if (evento is null)
        {
            return Results.NotFound($"No existe el evento {id}.");
        }

        return Results.Ok(evento);
    }

    private static async Task<IResult> BuscarEventos(FiltroEventosDto filtro, [FromServices] IEventoServicio servicio, CancellationToken cancellationToken)
    {
        if (filtro.Desde?.Date > filtro.Hasta?.Date)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["Hasta"] = ["La fecha final debe ser igual o posterior a la fecha inicial."]
            });
        }

        return Results.Ok(await servicio.BuscarProximosEventosAsync(filtro, cancellationToken));
    }
}
