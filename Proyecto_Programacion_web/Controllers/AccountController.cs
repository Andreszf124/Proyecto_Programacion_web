using System.Security.Cryptography;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Programacion_web.Domain.Entities;
using Proyecto_Programacion_web.Infrastructure.Data;
using Proyecto_Programacion_web.Models;

namespace Proyecto_Programacion_web.Controllers;

public class AccountController(GymDbContext db) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel());

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);

        var correo = model.Correo.Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.SingleOrDefaultAsync(x => x.Correo == correo && x.Activo);
        if (usuario is null || !VerifyPassword(model.Contrasena, usuario.Contrasena))
        {
            ModelState.AddModelError(string.Empty, "El correo o la contraseña no son válidos.");
            return View(model);
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreCompleto),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString())
        };
        await HttpContext.SignInAsync("GymCookie", new ClaimsPrincipal(new ClaimsIdentity(claims, "GymCookie")));
        return LocalRedirect(returnUrl ?? Url.Action("Index", "Home")!);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var correo = model.Correo.Trim().ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(x => x.Correo == correo))
        {
            ModelState.AddModelError(nameof(model.Correo), "Ya existe un usuario con ese correo.");
            return View(model);
        }

        var usuario = new Usuario
        {
            NombreCompleto = model.NombreCompleto.Trim(),
            Correo = correo,
            Contrasena = HashPassword(model.Contrasena),
            Rol = model.Rol,
            Activo = true
        };

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();

        switch (usuario.Rol)
        {
            case RolUsuario.Estudiante:
                db.Estudiantes.Add(new Estudiante { UsuarioId = usuario.Id });
                break;
            case RolUsuario.Entrenador:
                db.Entrenadores.Add(new Entrenador { UsuarioId = usuario.Id });
                break;
            case RolUsuario.Recepcionista:
                db.Recepcionistas.Add(new Recepcionista { UsuarioId = usuario.Id });
                break;
        }

        await db.SaveChangesAsync();
        TempData["Mensaje"] = "La cuenta fue registrada correctamente. Ya puede iniciar sesión.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("GymCookie");
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string storedPassword)
    {
        var parts = storedPassword.Split('.', 2);
        if (parts.Length != 2) return false;

        try
        {
            var salt = Convert.FromBase64String(parts[0]);
            var expected = Convert.FromBase64String(parts[1]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
