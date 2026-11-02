using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;
using Proyecto_Programacion_web.Models;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Roles = "Entrenador,Recepcionista,Dueno")]
public class ClasesPrivadasController(GymDbContext db, IGymValidationService validation) : Controller
{
    private static readonly string[] HorasPermitidas = Enumerable.Range(7, 15).Select(hora => $"{hora:00}:00").ToArray();

    public async Task<IActionResult> Index() => View(await db.ClasesPrivadas.Include(x => x.Estudiante).ThenInclude(x => x.Usuario).Include(x => x.Entrenador).ThenInclude(x => x.Usuario).Include(x => x.Sala).OrderBy(x => x.Inicio).ToListAsync());

    [Authorize(Roles = "Entrenador,Dueno")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        var entrenadorId = await GetCurrentTrainerIdAsync();
        return View(new PrivateClassViewModel { EntrenadorId = entrenadorId ?? 0 });
    }

    [Authorize(Roles = "Entrenador,Dueno")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrivateClassViewModel model)
    {
        var entrenadorActualId = await GetCurrentTrainerIdAsync();
        if (User.IsInRole("Entrenador")) model.EntrenadorId = entrenadorActualId ?? 0;
        if (!IsValidHour(model.HoraInicio)) ModelState.AddModelError(nameof(model.HoraInicio), "Seleccione una hora entre 07:00 y 21:00.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }

        if (model.SalaId.HasValue && !await validation.IsRoomAvailableAsync(model.SalaId.Value, model.Inicio, model.Fin))
        {
            ModelState.AddModelError(string.Empty, "No se puede crear la clase: la sala ya está ocupada en el horario seleccionado. Elige otra sala o una hora diferente.");
            await LoadOptionsAsync();
            return View(model);
        }

        db.ClasesPrivadas.Add(new ClasePrivada
        {
            EstudianteId = model.EstudianteId,
            EntrenadorId = model.EntrenadorId,
            SalaId = model.SalaId,
            Inicio = model.Inicio,
            Fin = model.Fin,
            Observaciones = model.Nota,
            Estado = EstadoSolicitud.Aceptada
        });
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "La clase privada fue registrada.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Entrenador,Dueno")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var clase = await db.ClasesPrivadas.FindAsync(id);
        if (clase is null) return NotFound();
        if (!await CanEditAsync(clase)) return Forbid();

        await LoadOptionsAsync();
        return View(new PrivateClassViewModel
        {
            Id = clase.Id,
            EstudianteId = clase.EstudianteId,
            EntrenadorId = clase.EntrenadorId,
            SalaId = clase.SalaId,
            Fecha = clase.Inicio.Date,
            HoraInicio = clase.Inicio.ToString("HH:mm"),
            Nota = clase.Observaciones
        });
    }

    [Authorize(Roles = "Entrenador,Dueno")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PrivateClassViewModel model)
    {
        var clase = await db.ClasesPrivadas.FindAsync(model.Id);
        if (clase is null) return NotFound();
        if (!await CanEditAsync(clase)) return Forbid();

        var entrenadorActualId = await GetCurrentTrainerIdAsync();
        if (User.IsInRole("Entrenador")) model.EntrenadorId = entrenadorActualId ?? 0;
        if (!IsValidHour(model.HoraInicio)) ModelState.AddModelError(nameof(model.HoraInicio), "Seleccione una hora entre 07:00 y 21:00.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }

        if (model.SalaId.HasValue && !await validation.IsRoomAvailableAsync(model.SalaId.Value, model.Inicio, model.Fin, privateClassId: model.Id))
        {
            ModelState.AddModelError(string.Empty, "No se puede actualizar la clase: la sala ya está ocupada en el horario seleccionado.");
            await LoadOptionsAsync();
            return View(model);
        }

        clase.EstudianteId = model.EstudianteId;
        clase.SalaId = model.SalaId;
        clase.Inicio = model.Inicio;
        clase.Fin = model.Fin;
        clase.Observaciones = model.Nota;
        if (User.IsInRole("Dueno")) clase.EntrenadorId = model.EntrenadorId;
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "La clase privada fue actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Entrenador,Dueno")]
    [HttpGet]
    public async Task<IActionResult> AvailableHours(int salaId, DateTime fecha, int? claseId = null)
    {
        if (salaId <= 0) return Json(Array.Empty<object>());

        var inicioDia = fecha.Date.AddHours(7);
        var finDia = fecha.Date.AddHours(22);
        var reservas = await db.ReservasSala
            .Where(x => x.SalaId == salaId && x.Estado != EstadoReserva.Cancelada && x.Inicio < finDia && x.Fin > inicioDia)
            .Select(x => new { x.Inicio, x.Fin })
            .ToListAsync();
        var clases = await db.ClasesPrivadas
            .Where(x => x.SalaId == salaId && x.Id != claseId && x.Estado == EstadoSolicitud.Aceptada && x.Inicio < finDia && x.Fin > inicioDia)
            .Select(x => new { x.Inicio, x.Fin })
            .ToListAsync();

        var ocupados = reservas.Concat(clases).ToList();
        var disponibles = HorasPermitidas
            .Select(hora => new
            {
                Hora = hora,
                Inicio = fecha.Date.Add(TimeSpan.Parse(hora)),
                Fin = fecha.Date.Add(TimeSpan.Parse(hora)).AddHours(1)
            })
            .Where(franja => ocupados.All(x => franja.Fin <= x.Inicio || franja.Inicio >= x.Fin))
            .Select(franja => new { value = franja.Hora, text = $"{franja.Hora} — {franja.Fin:HH\\:mm}" })
            .ToList();

        return Json(disponibles);
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.Estudiantes = await db.Estudiantes.Include(x => x.Usuario).Where(x => x.Usuario.Activo).ToListAsync();
        ViewBag.Entrenadores = await db.Entrenadores.Include(x => x.Usuario).Where(x => x.Usuario.Activo).ToListAsync();
        ViewBag.Salas = await db.Salas.Where(x => x.Disponible).ToListAsync();
        ViewBag.Horas = HorasPermitidas;
    }

    private async Task<int?> GetCurrentTrainerIdAsync()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var userId)
            ? await db.Entrenadores.Where(x => x.UsuarioId == userId).Select(x => (int?)x.Id).SingleOrDefaultAsync()
            : null;
    }

    private static bool IsValidHour(string? hour) => hour is not null && HorasPermitidas.Contains(hour);

    private async Task<bool> CanEditAsync(ClasePrivada clase)
    {
        if (User.IsInRole("Dueno")) return true;
        var entrenadorId = await GetCurrentTrainerIdAsync();
        return User.IsInRole("Entrenador") && entrenadorId == clase.EntrenadorId;
    }
}
