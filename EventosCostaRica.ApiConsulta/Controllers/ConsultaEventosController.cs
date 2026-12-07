using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventosCostaRica.ApiConsulta.Controllers;

[ApiController]
[Route("api/consulta/eventos")]
[AllowAnonymous]
public class ConsultaEventosController : ControllerBase
{
    private readonly IEventoServicio _eventoServicio;

    public ConsultaEventosController(IEventoServicio eventoServicio)
    {
        _eventoServicio = eventoServicio;
    }

    [HttpGet("proximos")]
    public async Task<ActionResult<List<EventoDto>>> ObtenerProximosEventos(CancellationToken cancellationToken)
    {
        return Ok(await _eventoServicio.ObtenerProximosEventosAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventoDto>> ObtenerEvento(int id, CancellationToken cancellationToken)
    {
        var evento = await _eventoServicio.ObtenerEventoPorIdAsync(id, cancellationToken);
        return evento is null ? NotFound() : Ok(evento);
    }
}
