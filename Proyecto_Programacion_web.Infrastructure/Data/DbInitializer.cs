using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(GymDbContext db)
    {
        var salasIniciales = new[]
        {
            (Nombre: "Sala de bicicletas", Capacidad: 20),
            (Nombre: "Sala de zumba", Capacidad: 25),
            (Nombre: "Sala de cardio", Capacidad: 20)
        };

        foreach (var salaInicial in salasIniciales)
        {
            if (!await db.Salas.AnyAsync(x => x.Nombre == salaInicial.Nombre))
            {
                db.Salas.Add(new Sala { Nombre = salaInicial.Nombre, Capacidad = salaInicial.Capacidad, Disponible = true });
            }
        }

        if (!await db.Maquinas.AnyAsync())
        {
            db.Maquinas.AddRange(
                new Maquina { Nombre = "Caminadora", Tipo = "Cardio", Cantidad = 6, Estado = EstadoMaquina.Disponible, Descripcion = "Caminadora eléctrica para ejercicio cardiovascular." },
                new Maquina { Nombre = "Bicicleta estacionaria", Tipo = "Cardio", Cantidad = 5, Estado = EstadoMaquina.Disponible, Descripcion = "Bicicleta para calentamiento y resistencia." },
                new Maquina { Nombre = "Prensa de piernas", Tipo = "Fuerza", Cantidad = 2, Estado = EstadoMaquina.Disponible, Descripcion = "Máquina para trabajo de piernas." },
                new Maquina { Nombre = "Banco multifuncional", Tipo = "Fuerza", Cantidad = 4, Estado = EstadoMaquina.Disponible, Descripcion = "Banco para ejercicios con pesas." });
        }

        if (!await db.Eventos.AnyAsync())
        {
            var lunes = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1);
            db.Eventos.AddRange(
                new Evento { Nombre = "Clase de movilidad", Descripcion = "Movilidad y estiramiento para todos los niveles.", Inicio = lunes.AddDays(1).AddHours(18), Fin = lunes.AddDays(1).AddHours(19), Ubicacion = "Sala principal" },
                new Evento { Nombre = "Circuito funcional", Descripcion = "Entrenamiento grupal de intensidad moderada.", Inicio = lunes.AddDays(3).AddHours(17), Fin = lunes.AddDays(3).AddHours(18), Ubicacion = "Sala funcional" },
                new Evento { Nombre = "Evaluación física", Descripcion = "Evaluación básica con el equipo de entrenadores.", Inicio = lunes.AddDays(5).AddHours(10), Fin = lunes.AddDays(5).AddHours(11), Ubicacion = "Recepción" });
        }

        var accounts = new[]
        {
            ("estudiante@gym.local", "Estudiante de Prueba", RolUsuario.Estudiante),
            ("entrenador@gym.local", "Entrenador de Prueba", RolUsuario.Entrenador),
            ("entrenador2@gym.local", "Segundo Entrenador", RolUsuario.Entrenador),
            ("recepcion@gym.local", "Recepcionista de Prueba", RolUsuario.Recepcionista),
            ("dueno@gym.local", "Dueño de Prueba", RolUsuario.Dueno)
        };

        foreach (var account in accounts)
        {
            if (await db.Usuarios.AnyAsync(x => x.Correo == account.Item1)) continue;

            var user = new Usuario
            {
                NombreCompleto = account.Item2,
                Correo = account.Item1,
                Contrasena = HashPassword("Gym123!"),
                Rol = account.Item3,
                Activo = true
            };
            db.Usuarios.Add(user);
            await db.SaveChangesAsync();

            switch (user.Rol)
            {
                case RolUsuario.Estudiante:
                    db.Estudiantes.Add(new Estudiante { UsuarioId = user.Id });
                    break;
                case RolUsuario.Entrenador:
                    db.Entrenadores.Add(new Entrenador { UsuarioId = user.Id });
                    break;
                case RolUsuario.Recepcionista:
                    db.Recepcionistas.Add(new Recepcionista { UsuarioId = user.Id });
                    break;
            }

            db.Perfiles.Add(new Perfil { UsuarioId = user.Id });
        }

        await db.SaveChangesAsync();
    }

    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
}
