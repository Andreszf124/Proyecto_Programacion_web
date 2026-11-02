using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;
using Proyecto_Programacion_web.Models;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Roles = "Entrenador,Dueno,Recepcionista")]
public class ReservasController(IRepository<ReservaSala> repository, IGymValidationService validation, GymDbContext db) : Controller
{
    private static readonly string[] HorasPermitidas = Enumerable.Range(7, 15).Select(hora => $"{hora:00}:00").ToArray();

    public async Task<IActionResult> Index(DateTime? semana, DateTime? dia)
    {
        var referencia = (semana ?? DateTime.Today).Date;
        var inicioSemana = StartOfWeek(referencia);
        var diaSeleccionado = (dia ?? inicioSemana).Date;
        if (diaSeleccionado < inicioSemana || diaSeleccionado >= inicioSemana.AddDays(7)) diaSeleccionado = inicioSemana;

        var finSemana = inicioSemana.AddDays(7);
        var userId = GetUserId();
        var entrenadorActualId = await db.Entrenadores.Where(x => x.UsuarioId == userId).Select(x => (int?)x.Id).SingleOrDefaultAsync();
        var reservas = await db.ReservasSala.Include(x => x.Sala).Include(x => x.Entrenador).ThenInclude(x => x.Usuario)
            .Where(x => x.Inicio < finSemana && x.Fin > inicioSemana && x.Estado != EstadoReserva.Cancelada).ToListAsync();
        var clases = await db.ClasesPrivadas.Include(x => x.Sala).Include(x => x.Entrenador).ThenInclude(x => x.Usuario)
            .Where(x => x.SalaId != null && x.Inicio < finSemana && x.Fin > inicioSemana && x.Estado == EstadoSolicitud.Aceptada).ToListAsync();

        var eventos = reservas.Select(x => new ReservaCalendarioItemViewModel
            {
                Id = x.Id, EsReserva = true, Tipo = "Reserva", Sala = x.Sala.Nombre,
                Entrenador = x.Entrenador.Usuario.NombreCompleto, Inicio = x.Inicio, Fin = x.Fin,
                PuedeEditar = User.IsInRole("Dueno") || (User.IsInRole("Entrenador") && x.EntrenadorId == entrenadorActualId)
            })
            .Concat(clases.Select(x => new ReservaCalendarioItemViewModel
            {
                Id = x.Id, Tipo = "Clase privada", Sala = x.Sala!.Nombre,
                Entrenador = x.Entrenador.Usuario.NombreCompleto, Inicio = x.Inicio, Fin = x.Fin,
                PuedeEditar = User.IsInRole("Dueno") || (User.IsInRole("Entrenador") && x.EntrenadorId == entrenadorActualId)
            }))
            .Where(x => x.Inicio.Date == diaSeleccionado).OrderBy(x => x.Inicio).ToList();

        return View(new ReservaCalendarioViewModel
        {
            Semana = inicioSemana,
            DiaSeleccionado = diaSeleccionado,
            Dias = Enumerable.Range(0, 7).Select(offset => inicioSemana.AddDays(offset)).ToList(),
            Eventos = eventos
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(DateTime? dia)
    {
        await LoadOptionsAsync();
        var fecha = (dia ?? DateTime.Today).Date;
        var entrenadorId = await GetCurrentTrainerIdAsync();
        return View(new ReservaViewModel { Fecha = fecha, EntrenadorId = entrenadorId ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservaViewModel model)
    {
        var entrenadorId = await GetCurrentTrainerIdAsync();
        if (User.IsInRole("Entrenador")) model.EntrenadorId = entrenadorId ?? 0;
        if (!IsValidHour(model.HoraInicio)) ModelState.AddModelError(nameof(model.HoraInicio), "Seleccione una hora entre 07:00 y 21:00.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }

        if (!await validation.IsRoomAvailableAsync(model.SalaId, model.Inicio, model.Fin))
        {
            ModelState.AddModelError(string.Empty, "La sala no está disponible en ese horario.");
            await LoadOptionsAsync();
            return View(model);
        }

        await repository.AddAsync(new ReservaSala { SalaId = model.SalaId, EntrenadorId = model.EntrenadorId, Inicio = model.Inicio, Fin = model.Fin, Estado = EstadoReserva.Confirmada });
        await repository.SaveChangesAsync();
        TempData["Mensaje"] = "La reserva fue registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var reserva = await db.ReservasSala.FindAsync(id);
        if (reserva is null) return NotFound();
        if (!await CanEditAsync(reserva)) return Forbid();
        await LoadOptionsAsync();
        return View(new ReservaViewModel { Id = reserva.Id, SalaId = reserva.SalaId, EntrenadorId = reserva.EntrenadorId, Fecha = reserva.Inicio.Date, HoraInicio = reserva.Inicio.ToString("HH:mm") });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ReservaViewModel model)
    {
        var reserva = await db.ReservasSala.FindAsync(model.Id);
        if (reserva is null) return NotFound();
        if (!await CanEditAsync(reserva)) return Forbid();
        if (!IsValidHour(model.HoraInicio)) ModelState.AddModelError(nameof(model.HoraInicio), "Seleccione una hora entre 07:00 y 21:00.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }

        if (!await validation.IsRoomAvailableAsync(model.SalaId, model.Inicio, model.Fin, reserva.Id))
        {
            ModelState.AddModelError(string.Empty, "La sala no está disponible en ese horario.");
            await LoadOptionsAsync();
            return View(model);
        }

        reserva.SalaId = model.SalaId;
        reserva.Inicio = model.Inicio;
        reserva.Fin = model.Fin;
        if (User.IsInRole("Dueno")) reserva.EntrenadorId = model.EntrenadorId;
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "La reserva fue actualizada correctamente.";
        return RedirectToAction(nameof(Index), new { dia = reserva.Inicio.Date.ToString("yyyy-MM-dd") });
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.Salas = await db.Salas.Where(x => x.Disponible).OrderBy(x => x.Nombre).ToListAsync();
        ViewBag.Entrenadores = await db.Entrenadores.Include(x => x.Usuario).Where(x => x.Usuario.Activo).OrderBy(x => x.Usuario.NombreCompleto).ToListAsync();
        ViewBag.Horas = HorasPermitidas;
    }

    private async Task<bool> CanEditAsync(ReservaSala reserva)
    {
        if (User.IsInRole("Dueno")) return true;
        var trainerId = await GetCurrentTrainerIdAsync();
        return User.IsInRole("Entrenador") && trainerId == reserva.EntrenadorId;
    }

    private async Task<int?> GetCurrentTrainerIdAsync()
    {
        var userId = GetUserId();
        return await db.Entrenadores.Where(x => x.UsuarioId == userId).Select(x => (int?)x.Id).SingleOrDefaultAsync();
    }

    private int GetUserId() => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    private static bool IsValidHour(string? hour) => hour is not null && HorasPermitidas.Contains(hour);

    private static DateTime StartOfWeek(DateTime date)
    {
        var difference = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.Date.AddDays(-difference);
    }
}