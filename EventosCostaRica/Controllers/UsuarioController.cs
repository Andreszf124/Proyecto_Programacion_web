using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using EventosCostaRica.Domain;
using EventosCostaRica.Helpers;

namespace EventosCostaRica.Controllers
{
    [Authorize(Roles = Rol.Administrador)]
    public class UsuarioController : Controller
    {
        private readonly IUsuarioServicio _usuarioServicio;

        public UsuarioController(IUsuarioServicio usuarioServicio)
        {
            _usuarioServicio = usuarioServicio;
        }

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            ViewBag.Roles = await _usuarioServicio.ObtenerRolesAsync(cancellationToken);
            return View();
        }

        public async Task<IActionResult> ObtenerUsuarios(CancellationToken cancellationToken)
        {
            var usuarios = await _usuarioServicio.ObtenerUsuariosAsync(cancellationToken);
            return Json(usuarios);
        }

        public async Task<IActionResult> ObtenerUsuarioPorId(int id, CancellationToken cancellationToken)
        {
            var usuario = await _usuarioServicio.ObtenerUsuarioPorIdAsync(id, cancellationToken);
            return Json(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> CrearUsuario(UsuarioDto usuario, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var respuesta = await _usuarioServicio.CrearUsuarioAsync(usuario, cancellationToken);
            return Json(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> ActualizarUsuario(UsuarioDto usuario, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var respuesta = await _usuarioServicio.ActualizarUsuarioAsync(usuario, cancellationToken);
            return Json(respuesta);
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarUsuario(int id, CancellationToken cancellationToken)
        {
            var respuesta = await _usuarioServicio.EliminarUsuarioAsync(id, User.ObtenerIdUsuario(), cancellationToken);
            return Json(respuesta);
        }
    }
}
