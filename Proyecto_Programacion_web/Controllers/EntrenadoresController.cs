using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Roles = "Entrenador,Dueno")]
public class EntrenadoresController(IRepository<Entrenador> repository) : Controller
{
    public async Task<IActionResult> Index() => View(await repository.GetAllAsync());
}
