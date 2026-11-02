using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Infrastructure.Data;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Roles = "Estudiante,Dueno")]
public class EventosController(GymDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var inicioSemana = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
        var finSemana = inicioSemana.AddDays(7);
        var eventos = await db.Eventos.Where(x => x.Inicio >= inicioSemana && x.Inicio < finSemana).OrderBy(x => x.Inicio).ToListAsync();
        return View(eventos);
    }
}
