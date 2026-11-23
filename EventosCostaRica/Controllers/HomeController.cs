using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Models;

namespace EventosCostaRica.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IEventoServicio _eventoServicio;

        public HomeController(IEventoServicio eventoServicio)
        {
            _eventoServicio = eventoServicio;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var eventos = await _eventoServicio.ObtenerProximosEventosAsync(cancellationToken);
            return View(eventos);
        }

        [AllowAnonymous]
        public IActionResult Estado(int codigo)
        {
            Response.StatusCode = codigo;
            return View(codigo);
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
