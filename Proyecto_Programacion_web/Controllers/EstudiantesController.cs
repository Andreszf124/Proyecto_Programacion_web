using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Policy = "PersonalGym")]
public class EstudiantesController(IRepository<Estudiante> repository) : Controller
{
    public async Task<IActionResult> Index() => View(await repository.GetAllAsync());
}
