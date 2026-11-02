using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;
using Proyecto_Programacion_web.Models;

namespace Proyecto_Programacion_web.Controllers;

[Authorize]
public class PlanesController(GymDbContext db) : Controller
{
    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> Index()
    {
        var estudianteId = await GetStudentIdAsync();
        if (estudianteId is null) return Forbid();
        var solicitudes = await db.SolicitudesPlan.Include(x => x.Entrenador).ThenInclude(x => x.Usuario).Include(x => x.Plan).Where(x => x.EstudianteId == estudianteId).OrderByDescending(x => x.FechaSolicitud).ToListAsync();
        return View("StudentIndex", solicitudes);
    }

    [Authorize(Roles = "Estudiante")]
    [HttpGet]
    public async Task<IActionResult> RequestPlan()
    {
        ViewBag.Entrenadores = await db.Entrenadores.Include(x => x.Usuario).Where(x => x.Usuario.Activo).OrderBy(x => x.Usuario.NombreCompleto).ToListAsync();
        return View(new PlanRequestViewModel());
    }

    [Authorize(Roles = "Estudiante")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestPlan(PlanRequestViewModel model)
    {
        var estudianteId = await GetStudentIdAsync();
        if (estudianteId is null) return Forbid();
        if (!ModelState.IsValid)
        {
            ViewBag.Entrenadores = await db.Entrenadores.Include(x => x.Usuario).ToListAsync();
            return View(model);
        }
        db.SolicitudesPlan.Add(new SolicitudPlan { EstudianteId = estudianteId.Value, EntrenadorId = model.EntrenadorId, ComentarioEstudiante = model.ComentarioEstudiante });
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "La solicitud fue enviada al entrenador.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Entrenador,Dueno")]
    public async Task<IActionResult> Requests()
    {
        var query = db.SolicitudesPlan.Include(x => x.Estudiante).ThenInclude(x => x.Usuario).Include(x => x.Entrenador).ThenInclude(x => x.Usuario).Include(x => x.Plan).AsQueryable();
        var trainingQuery = db.SolicitudesEntrenamientoPrivado.Include(x => x.Estudiante).ThenInclude(x => x.Usuario).Include(x => x.Entrenador).ThenInclude(x => x.Usuario).AsQueryable();
        if (User.IsInRole("Entrenador"))
        {
            var entrenadorId = await GetTrainerIdAsync();
            if (entrenadorId is null) return Forbid();
            query = query.Where(x => x.EntrenadorId == entrenadorId);
            trainingQuery = trainingQuery.Where(x => x.EntrenadorId == entrenadorId);
        }
        return View(new SolicitudesViewModel
        {
            SolicitudesPlan = await query.OrderByDescending(x => x.FechaSolicitud).ToListAsync(),
            SolicitudesEntrenamiento = await trainingQuery.OrderByDescending(x => x.FechaSolicitud).ToListAsync()
        });
    }

    [Authorize(Roles = "Entrenador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Respond(PlanResponseViewModel model)
    {
        var entrenadorId = await GetTrainerIdAsync();
        var solicitud = await db.SolicitudesPlan.Include(x => x.Plan).SingleOrDefaultAsync(x => x.Id == model.SolicitudId && x.EntrenadorId == entrenadorId);
        if (solicitud is null) return NotFound();
        solicitud.Estado = model.Aceptar ? EstadoSolicitud.Aceptada : EstadoSolicitud.Rechazada;
        if (model.Aceptar) solicitud.Plan = new PlanActividadFisica { Nombre = model.Nombre, Detalle = model.Detalle };
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "La solicitud fue actualizada.";
        return RedirectToAction(nameof(Requests));
    }

    private async Task<int?> GetStudentIdAsync()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var userId) ? await db.Estudiantes.Where(x => x.UsuarioId == userId).Select(x => (int?)x.Id).SingleOrDefaultAsync() : null;
    }

    private async Task<int?> GetTrainerIdAsync()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var userId) ? await db.Entrenadores.Where(x => x.UsuarioId == userId).Select(x => (int?)x.Id).SingleOrDefaultAsync() : null;
    }
}
