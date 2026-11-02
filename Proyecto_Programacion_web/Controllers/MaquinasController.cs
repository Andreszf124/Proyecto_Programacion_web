using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Roles = "Estudiante,Recepcionista,Dueno")]
public class MaquinasController(GymDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Maquinas.OrderBy(x => x.Nombre).ToListAsync());

    [Authorize(Roles = "Dueno")]
    [HttpGet]
    public IActionResult Create() => View(new Maquina());

    [Authorize(Roles = "Dueno")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Maquina maquina)
    {
        if (!ModelState.IsValid) return View(maquina);
        db.Maquinas.Add(maquina);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
