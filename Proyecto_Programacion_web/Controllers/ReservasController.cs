using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Models;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Roles = "Entrenador,Dueno,Recepcionista")]
public class ReservasController(IRepository<ReservaSala> repository, IGymValidationService validation) : Controller
{
    public async Task<IActionResult> Index() => View(await repository.GetAllAsync());

    [HttpGet]
    public IActionResult Create() => View(new ReservaViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservaViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        if (!await validation.IsRoomAvailableAsync(model.SalaId, model.Inicio, model.Fin))
        {
            ModelState.AddModelError(string.Empty, "La sala no está disponible en ese horario.");
            return View(model);
        }

        await repository.AddAsync(new ReservaSala
        {
            SalaId = model.SalaId,
            EntrenadorId = model.EntrenadorId,
            Inicio = model.Inicio,
            Fin = model.Fin,
            Estado = EstadoReserva.Confirmada
        });
        await repository.SaveChangesAsync();
        TempData["Mensaje"] = "La reserva fue registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
