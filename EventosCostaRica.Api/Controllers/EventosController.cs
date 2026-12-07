using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventosCostaRica.Api.Controllers;

[ApiController]
[Route("api/eventos")]
public class EventosController : ControllerBase
{
    private readonly IEventoServicio _eventoServicio;

    public EventosController(IEventoServicio eventoServicio)
    {
        _eventoServicio = eventoServicio;
    }

    [HttpGet]
    [AllowAnonymous]
    [EndpointSummary("Obtiene todos los eventos")]
    public async Task<ActionResult<List<EventoDto>>> ObtenerEventos(CancellationToken cancellationToken)
    {
        return Ok(await _eventoServicio.ObtenerEventosAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [EndpointSummary("Obtiene el detalle de un evento")]
    public async Task<ActionResult<EventoDto>> ObtenerEvento(int id, CancellationToken cancellationToken)
    {
        var evento = await _eventoServicio.ObtenerEventoPorIdAsync(id, cancellationToken);
        return evento is null ? NotFound() : Ok(evento);
    }

    [HttpPost]
    [Authorize(Roles = Rol.Administrador)]
    [EndpointSummary("Crea un evento (solo administrador)")]
    public async Task<IActionResult> CrearEvento([FromBody] EventoDto evento, CancellationToken cancellationToken)
    {
        var respuesta = await _eventoServicio.CrearEventoAsync(evento, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Rol.Administrador)]
    [EndpointSummary("Actualiza un evento (solo administrador)")]
    public async Task<IActionResult> ActualizarEvento(int id, [FromBody] EventoDto evento, CancellationToken cancellationToken)
    {
        evento.Id = id;
        var respuesta = await _eventoServicio.ActualizarEventoAsync(evento, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Rol.Administrador)]
    [EndpointSummary("Elimina un evento sin boletos vendidos (solo administrador)")]
    public async Task<IActionResult> EliminarEvento(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _eventoServicio.EliminarEventoAsync(id, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
