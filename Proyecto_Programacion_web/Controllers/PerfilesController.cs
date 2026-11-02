using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;
using Proyecto_Programacion_web.Models;

namespace Proyecto_Programacion_web.Controllers;

[Authorize]
public class PerfilesController(GymDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var usuario = await db.Usuarios.SingleAsync(x => x.Id == userId);
        var perfil = await db.Perfiles.SingleOrDefaultAsync(x => x.UsuarioId == userId) ?? new Perfil { UsuarioId = userId };
        return View(new PerfilViewModel { NombreCompleto = usuario.NombreCompleto, Correo = usuario.Correo, Telefono = perfil.Telefono, Objetivo = perfil.Objetivo, Informacion = perfil.Informacion });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(PerfilViewModel model)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var perfil = await db.Perfiles.SingleOrDefaultAsync(x => x.UsuarioId == userId);
        if (perfil is null) { perfil = new Perfil { UsuarioId = userId }; db.Perfiles.Add(perfil); }
        perfil.Telefono = model.Telefono;
        perfil.Objetivo = model.Objetivo;
        perfil.Informacion = model.Informacion;
        var usuario = await db.Usuarios.FindAsync(userId);
        if (usuario is not null) usuario.NombreCompleto = model.NombreCompleto;
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "El perfil fue actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
