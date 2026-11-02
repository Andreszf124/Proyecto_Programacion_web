using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Domain.Entities;

public enum RolUsuario { Estudiante, Entrenador, Recepcionista, Dueno }
public enum EstadoReserva { Pendiente, Confirmada, Cancelada }

public class Usuario
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string NombreCompleto { get; set; } = string.Empty;
    [Required, EmailAddress, MaxLength(150)] public string Correo { get; set; } = string.Empty;
    [Required] public string Contrasena { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    public bool Activo { get; set; } = true;
}

public class PlanMembresia
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int DuracionDias { get; set; } = 30;
    public bool Activo { get; set; } = true;
    public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
}

public class Estudiante
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
    public ICollection<Rutina> Rutinas { get; set; } = new List<Rutina>();
}

public class Entrenador
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public ICollection<Rutina> Rutinas { get; set; } = new List<Rutina>();
    public ICollection<ReservaSala> Reservas { get; set; } = new List<ReservaSala>();
}

public class Recepcionista
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}

public class Membresia
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;
    public int PlanMembresiaId { get; set; }
    public PlanMembresia PlanMembresia { get; set; } = null!;
    public DateTime FechaInicio { get; set; } = DateTime.Today;
    public DateTime FechaFin { get; set; } = DateTime.Today.AddDays(30);
    public bool Activa => FechaFin >= DateTime.Today;
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}

public class Pago
{
    public int Id { get; set; }
    public int MembresiaId { get; set; }
    public Membresia Membresia { get; set; } = null!;
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    [MaxLength(40)] public string Metodo { get; set; } = "Efectivo";
}

public class Sala
{
    public int Id { get; set; }
    [Required, MaxLength(80)] public string Nombre { get; set; } = string.Empty;
    public int Capacidad { get; set; }
    public bool Disponible { get; set; } = true;
    public ICollection<Actividad> Actividades { get; set; } = new List<Actividad>();
    public ICollection<ReservaSala> Reservas { get; set; } = new List<ReservaSala>();
}

public class Actividad
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nombre { get; set; } = string.Empty;
    public int SalaId { get; set; }
    public Sala Sala { get; set; } = null!;
    public int EntrenadorId { get; set; }
    public Entrenador Entrenador { get; set; } = null!;
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
}

public class Rutina
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nombre { get; set; } = string.Empty;
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;
    public int EntrenadorId { get; set; }
    public Entrenador Entrenador { get; set; } = null!;
    public DateTime FechaAsignacion { get; set; } = DateTime.Today;
    public ICollection<Ejercicio> Ejercicios { get; set; } = new List<Ejercicio>();
}

public class Ejercicio
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(300)] public string? Instrucciones { get; set; }
    public int Series { get; set; }
    public int Repeticiones { get; set; }
    public int RutinaId { get; set; }
    public Rutina Rutina { get; set; } = null!;
}

public class ReservaSala
{
    public int Id { get; set; }
    public int SalaId { get; set; }
    public Sala Sala { get; set; } = null!;
    public int EntrenadorId { get; set; }
    public Entrenador Entrenador { get; set; } = null!;
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public EstadoReserva Estado { get; set; } = EstadoReserva.Pendiente;
}
