using System.ComponentModel.DataAnnotations;

namespace Proyecto_Programacion_web.Domain.Entities;

public enum EstadoSolicitud { Pendiente, Aceptada, Rechazada }
public enum EstadoMaquina { Disponible, Mantenimiento, FueraDeServicio }
public enum TipoSolicitante { Estudiante, Entrenador }

public class Maquina
{
    public int Id { get; set; }
    [Required, MaxLength(100)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(80)] public string Tipo { get; set; } = string.Empty;
    [MaxLength(300)] public string? Descripcion { get; set; }
    public int Cantidad { get; set; } = 1;
    public EstadoMaquina Estado { get; set; } = EstadoMaquina.Disponible;
}

public class Evento
{
    public int Id { get; set; }
    [Required, MaxLength(120)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(300)] public string? Descripcion { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    [MaxLength(100)] public string? Ubicacion { get; set; }
}

public class Perfil
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    [MaxLength(30)] public string? Telefono { get; set; }
    [MaxLength(300)] public string? Objetivo { get; set; }
    [MaxLength(500)] public string? Informacion { get; set; }
}

public class SolicitudPlan
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;
    public int EntrenadorId { get; set; }
    public Entrenador Entrenador { get; set; } = null!;
    [MaxLength(500)] public string? ComentarioEstudiante { get; set; }
    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
    public DateTime FechaSolicitud { get; set; } = DateTime.Now;
    public PlanActividadFisica? Plan { get; set; }
}

public class PlanActividadFisica
{
    public int Id { get; set; }
    public int SolicitudPlanId { get; set; }
    public SolicitudPlan SolicitudPlan { get; set; } = null!;
    [Required, MaxLength(120)] public string Nombre { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Detalle { get; set; } = string.Empty;
    public DateTime FechaEnvio { get; set; } = DateTime.Now;
    public bool Activo { get; set; } = true;
}

public class SolicitudEntrenamientoPrivado
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;
    public int EntrenadorId { get; set; }
    public Entrenador Entrenador { get; set; } = null!;
    public TipoSolicitante SolicitadoPor { get; set; }
    [MaxLength(500)] public string? Comentario { get; set; }
    public DateTime FechaPreferida { get; set; }
    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
    public DateTime FechaSolicitud { get; set; } = DateTime.Now;
}

public class ClasePrivada
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public Estudiante Estudiante { get; set; } = null!;
    public int EntrenadorId { get; set; }
    public Entrenador Entrenador { get; set; } = null!;
    public int? SalaId { get; set; }
    public Sala? Sala { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
    [MaxLength(500)] public string? Observaciones { get; set; }
}
