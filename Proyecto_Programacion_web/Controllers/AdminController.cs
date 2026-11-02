using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto_Programacion_web.Controllers;

[Authorize(Policy = "SoloDueno")]
public class AdminController : Controller
{
    public IActionResult Index() => View();
}
