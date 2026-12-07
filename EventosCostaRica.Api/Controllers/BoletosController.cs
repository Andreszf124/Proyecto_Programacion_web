using System.Security.Claims;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventosCostaRica.Api.Controllers;

[ApiController]
[Route("api/boletos")]
public class BoletosController : ControllerBase
{
    private readonly IBoletoServicio _boletoServicio;

    public BoletosController(IBoletoServicio boletoServicio)
    {
        _boletoServicio = boletoServicio;
    }

    [HttpGet("evento/{idEvento:int}/ocupados")]
    [AllowAnonymous]
    [EndpointSummary("Obtiene los asientos ocupados de un evento")]
    public async Task<ActionResult<List<string>>> ObtenerAsientosOcupados(int idEvento, CancellationToken cancellationToken)
    {
        return Ok(await _boletoServicio.ObtenerAsientosOcupadosAsync(idEvento, cancellationToken));
    }

    [HttpPost]
    [Authorize]
    [EndpointSummary("Compra boletos para el usuario que inició sesión")]
    public async Task<IActionResult> Comprar([FromBody] CompraDto compra, CancellationToken cancellationToken)
    {
        var idUsuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idUsuarioClaim, out var idUsuario))
        {
            return Unauthorized();
        }

        var respuesta = await _boletoServicio.ComprarBoletosAsync(compra, idUsuario, cancellationToken);
        return StatusCode(respuesta.Codigo, respuesta);
    }
}
