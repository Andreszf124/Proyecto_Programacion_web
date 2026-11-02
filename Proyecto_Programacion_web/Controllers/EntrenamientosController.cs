using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;
using Proyecto_Programacion_web.Models;

namespace Proyecto_Programacion_web.Controllers;

[Authorize]
public class EntrenamientosController(GymDbContext db) : Controller
{
    [Authorize(Roles = "Estudiante")]
    [HttpGet]
    public async Task<IActionResult> RequestPrivate()
    {
        ViewBag.Entrenadores = await db.Entrenadores.Include(x => x.Usuario).Where(x => x.Usuario.Activo).ToListAsync();
        return View(new PrivateTrainingViewModel());
    }

    [Authorize(Roles = "Estudiante")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestPrivate(PrivateTrainingViewModel model)
    {
        var userId = GetUserId();
        var estudianteId = await db.Estudiantes.Where(x => x.UsuarioId == userId).Select(x => (int?)x.Id).SingleOrDefaultAsync();
        if (estudianteId is null) return Forbid();
        if (!ModelState.IsValid)
        {
            ViewBag.Entrenadores = await db.Entrenadores.Include(x => x.Usuario).ToListAsync();
            return View(model);
        }
        db.SolicitudesEntrenamientoPrivado.Add(new SolicitudEntrenamientoPrivado { EstudianteId = estudianteId.Value, EntrenadorId = model.EntrenadorId, FechaPreferida = model.FechaPreferida, Comentario = model.Comentario, SolicitadoPor = TipoSolicitante.Estudiante });
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "La solicitud de entrenamiento privado fue enviada.";
        return RedirectToAction(nameof(MyRequests));
    }

    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> MyRequests()
    {
        var estudianteId = await db.Estudiantes.Where(x => x.UsuarioId == GetUserId()).Select(x => (int?)x.Id).SingleOrDefaultAsync();
        if (estudianteId is null) return Forbid();
        return View(await db.SolicitudesEntrenamientoPrivado.Include(x => x.Entrenador).ThenInclude(x => x.Usuario).Where(x => x.EstudianteId == estudianteId).OrderByDescending(x => x.FechaSolicitud).ToListAsync());
    }

    [Authorize(Roles = "Entrenador,Dueno")]
    public async Task<IActionResult> Index()
    {
        return RedirectToAction("Requests", "Planes");
    }

    [Authorize(Roles = "Entrenador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Respond(int id, bool aceptar)
    {
        var entrenadorId = await db.Entrenadores.Where(x => x.UsuarioId == GetUserId()).Select(x => (int?)x.Id).SingleOrDefaultAsync();
        var solicitud = await db.SolicitudesEntrenamientoPrivado.SingleOrDefaultAsync(x => x.Id == id && x.EntrenadorId == entrenadorId);
        if (solicitud is null) return NotFound();
        solicitud.Estado = aceptar ? EstadoSolicitud.Aceptada : EstadoSolicitud.Rechazada;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
