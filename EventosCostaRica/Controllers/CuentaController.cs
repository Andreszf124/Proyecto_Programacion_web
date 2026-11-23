using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;

namespace EventosCostaRica.Controllers
{
    public class CuentaController : Controller
    {
        private readonly IUsuarioServicio _usuarioServicio;

        public CuentaController(IUsuarioServicio usuarioServicio)
        {
            _usuarioServicio = usuarioServicio;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginDto());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto login, string? returnUrl, CancellationToken cancellationToken)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(login);
            }

            var respuesta = await _usuarioServicio.IniciarSesionAsync(login, cancellationToken);

            if (!respuesta.EsCorrecto || respuesta.Dato is null)
            {
                ModelState.AddModelError(string.Empty, respuesta.Mensaje);
                return View(login);
            }

            await IniciarSesionCookieAsync(respuesta.Dato);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View(new RegistroDto());
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroDto registro, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(registro);
            }

            var respuesta = await _usuarioServicio.RegistrarClienteAsync(registro, cancellationToken);

            if (!respuesta.EsCorrecto)
            {
                ModelState.AddModelError(string.Empty, respuesta.Mensaje);
                return View(registro);
            }

            TempData["Mensaje"] = "Cuenta creada. Ya puede iniciar sesión con su correo.";
            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccesoDenegado()
        {
            return View();
        }

        private async Task IniciarSesionCookieAsync(UsuarioDto usuario)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad));
        }
    }
}
