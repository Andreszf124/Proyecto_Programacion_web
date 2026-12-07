using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Helpers;

namespace EventosCostaRica.Controllers
{
    [Authorize]
    public class BoletoController : Controller
    {
        private readonly IBoletoServicio _boletoServicio;
        private readonly IEventoServicio _eventoServicio;

        public BoletoController(IBoletoServicio boletoServicio, IEventoServicio eventoServicio)
        {
            _boletoServicio = boletoServicio;
            _eventoServicio = eventoServicio;
        }

        public async Task<IActionResult> Comprar(int id, [FromServices] IReloj reloj, CancellationToken cancellationToken)
        {
            var evento = await _eventoServicio.ObtenerEventoPorIdAsync(id, cancellationToken);

            if (evento is null)
            {
                return NotFound();
            }

            if (evento.Vendido || evento.Fecha < reloj.Ahora)
            {
                return RedirectToAction("Detalle", "Evento", new { id });
            }

            ViewData["AsientosOcupados"] = await _boletoServicio.ObtenerAsientosOcupadosAsync(id, cancellationToken);
            return View(evento);
        }

        public async Task<IActionResult> ObtenerAsientosOcupados(int id, CancellationToken cancellationToken)
        {
            var asientos = await _boletoServicio.ObtenerAsientosOcupadosAsync(id, cancellationToken);
            return Json(asientos);
        }

        [HttpPost]
        public async Task<IActionResult> ComprarBoletos(CompraDto compra, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var respuesta = await _boletoServicio.ComprarBoletosAsync(compra, User.ObtenerIdUsuario(), cancellationToken);
            return Json(respuesta);
        }

        public async Task<IActionResult> MisBoletos(CancellationToken cancellationToken)
        {
            var boletos = await _boletoServicio.ObtenerMisBoletosAsync(User.ObtenerIdUsuario(), cancellationToken);
            return View(boletos);
        }
    }
}
