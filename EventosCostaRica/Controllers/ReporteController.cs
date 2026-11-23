using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;

namespace EventosCostaRica.Controllers
{
    [Authorize(Roles = Rol.Administrador)]
    public class ReporteController : Controller
    {
        private readonly IReporteServicio _reporteServicio;

        public ReporteController(IReporteServicio reporteServicio)
        {
            _reporteServicio = reporteServicio;
        }

        public async Task<IActionResult> Ventas(CancellationToken cancellationToken)
        {
            var ventas = await _reporteServicio.ObtenerVentasPorEventoAsync(cancellationToken);
            return View(ventas);
        }

        public async Task<IActionResult> ExportarCsv(CancellationToken cancellationToken)
        {
            var archivo = await _reporteServicio.GenerarCsvVentasAsync(cancellationToken);
            return File(archivo, "text/csv", $"ventas-eventos-{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}
