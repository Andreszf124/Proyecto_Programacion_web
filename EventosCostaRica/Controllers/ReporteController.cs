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
            var csv = await _reporteServicio.GenerarCsvVentasAsync(cancellationToken);
            Response.Headers.ContentDisposition = $"attachment; filename=\"ventas-eventos-{DateTime.Now:yyyyMMdd}.csv\"";

            // El BOM permite que Excel muestre bien las tildes
            return Content("﻿" + csv, "text/csv; charset=utf-8");
        }
    }
}
