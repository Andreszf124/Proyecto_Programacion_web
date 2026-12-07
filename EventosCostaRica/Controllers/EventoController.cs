using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;

namespace EventosCostaRica.Controllers
{
    [Authorize]
    public class EventoController : Controller
    {
        private readonly IEventoServicio _eventoServicio;

        public EventoController(IEventoServicio eventoServicio)
        {
            _eventoServicio = eventoServicio;
        }

        [Authorize(Roles = Rol.Administrador)]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Detalle(int id, CancellationToken cancellationToken)
        {
            var evento = await _eventoServicio.ObtenerEventoPorIdAsync(id, cancellationToken);

            if (evento is null)
            {
                return NotFound();
            }

            return View(evento);
        }

        [Authorize(Roles = Rol.Administrador)]
        public async Task<IActionResult> ObtenerEventos(CancellationToken cancellationToken)
        {
            var eventos = await _eventoServicio.ObtenerEventosAsync(cancellationToken);
            return Json(eventos);
        }

        [Authorize(Roles = Rol.Administrador)]
        public async Task<IActionResult> ObtenerEventoPorId(int id, CancellationToken cancellationToken)
        {
            var evento = await _eventoServicio.ObtenerEventoPorIdAsync(id, cancellationToken);
            return Json(evento);
        }

        [HttpPost]
        [Authorize(Roles = Rol.Administrador)]
        public async Task<IActionResult> CrearEvento([Bind("Nombre,Descripcion,Lugar,Fecha,Precio,Banner")] EventoDto evento, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var respuesta = await _eventoServicio.CrearEventoAsync(evento, cancellationToken);
            return Json(respuesta);
        }

        [HttpPost]
        [Authorize(Roles = Rol.Administrador)]
        public async Task<IActionResult> ActualizarEvento(EventoDto evento, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var respuesta = await _eventoServicio.ActualizarEventoAsync(evento, cancellationToken);
            return Json(respuesta);
        }

        [HttpDelete]
        [Authorize(Roles = Rol.Administrador)]
        public async Task<IActionResult> EliminarEvento(int id, CancellationToken cancellationToken)
        {
            var respuesta = await _eventoServicio.EliminarEventoAsync(id, cancellationToken);
            return Json(respuesta);
        }
    }
}
