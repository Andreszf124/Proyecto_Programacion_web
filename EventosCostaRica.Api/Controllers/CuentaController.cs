using System.Security.Claims;
using EventosCostaRica.Application.Dtos;
using EventosCostaRica.Application.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventosCostaRica.Api.Controllers;

[ApiController]
[Route("api/cuenta")]
public class CuentaController : ControllerBase
{
    private readonly IUsuarioServicio _usuarioServicio;

    public CuentaController(IUsuarioServicio usuarioServicio)
    {
        _usuarioServicio = usuarioServicio;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EndpointSummary("Inicia sesión y devuelve la cookie de autenticación")]
    public async Task<IActionResult> Login([FromBody] LoginDto login, CancellationToken cancellationToken)
    {
        var respuesta = await _usuarioServicio.IniciarSesionAsync(login, cancellationToken);

        if (!respuesta.EsCorrecto || respuesta.Dato is null)
        {
            return Unauthorized(respuesta);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, respuesta.Dato.Id.ToString()),
            new Claim(ClaimTypes.Name, respuesta.Dato.Nombre),
            new Claim(ClaimTypes.Email, respuesta.Dato.Correo),
            new Claim(ClaimTypes.Role, respuesta.Dato.Rol)
        };

        var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad));

        return Ok(respuesta);
    }

    [HttpPost("logout")]
    [Authorize]
    [EndpointSummary("Cierra la sesión")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }
}
