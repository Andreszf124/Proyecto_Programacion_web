using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Programacion_web.Models;
using Proyecto_Programacion_web.Application.Interfaces;
using System.Diagnostics;

namespace Proyecto_Programacion_web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IGymDashboardService _dashboardService;

        public HomeController(ILogger<HomeController> logger, IGymDashboardService dashboardService)
        {
            _logger = logger;
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var dashboard = await _dashboardService.GetDashboardAsync();
            return View(new DashboardViewModel
            {
                Estudiantes = dashboard.Estudiantes,
                Entrenadores = dashboard.Entrenadores,
                Salas = dashboard.Salas,
                ActividadesHoy = dashboard.ActividadesHoy
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
