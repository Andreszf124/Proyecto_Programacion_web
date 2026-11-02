using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Domain.Entities;

namespace Proyecto_Programacion_web.Infrastructure.Data;

public class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Entrenador> Entrenadores => Set<Entrenador>();
    public DbSet<Recepcionista> Recepcionistas => Set<Recepcionista>();
    public DbSet<PlanMembresia> PlanesMembresia => Set<PlanMembresia>();
    public DbSet<Membresia> Membresias => Set<Membresia>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Sala> Salas => Set<Sala>();
    public DbSet<Actividad> Actividades => Set<Actividad>();
    public DbSet<Rutina> Rutinas => Set<Rutina>();
    public DbSet<Ejercicio> Ejercicios => Set<Ejercicio>();
    public DbSet<ReservaSala> ReservasSala => Set<ReservaSala>();
    public DbSet<Maquina> Maquinas => Set<Maquina>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Perfil> Perfiles => Set<Perfil>();
    public DbSet<SolicitudPlan> SolicitudesPlan => Set<SolicitudPlan>();
    public DbSet<PlanActividadFisica> PlanesActividadFisica => Set<PlanActividadFisica>();
    public DbSet<SolicitudEntrenamientoPrivado> SolicitudesEntrenamientoPrivado => Set<SolicitudEntrenamientoPrivado>();
    public DbSet<ClasePrivada> ClasesPrivadas => Set<ClasePrivada>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlanMembresia>().Property(x => x.Precio).HasPrecision(18, 2);
        modelBuilder.Entity<Pago>().Property(x => x.Monto).HasPrecision(18, 2);
        modelBuilder.Entity<Usuario>().HasIndex(x => x.Correo).IsUnique();
        modelBuilder.Entity<Estudiante>().HasOne(x => x.Usuario).WithOne().HasForeignKey<Estudiante>(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Entrenador>().HasOne(x => x.Usuario).WithOne().HasForeignKey<Entrenador>(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Recepcionista>().HasOne(x => x.Usuario).WithOne().HasForeignKey<Recepcionista>(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Actividad>().HasOne(x => x.Sala).WithMany(x => x.Actividades).HasForeignKey(x => x.SalaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Actividad>().HasOne(x => x.Entrenador).WithMany().HasForeignKey(x => x.EntrenadorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ReservaSala>().HasOne(x => x.Sala).WithMany(x => x.Reservas).HasForeignKey(x => x.SalaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ReservaSala>().HasOne(x => x.Entrenador).WithMany(x => x.Reservas).HasForeignKey(x => x.EntrenadorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Rutina>().HasOne(x => x.Estudiante).WithMany(x => x.Rutinas).HasForeignKey(x => x.EstudianteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Rutina>().HasOne(x => x.Entrenador).WithMany(x => x.Rutinas).HasForeignKey(x => x.EntrenadorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Membresia>().HasOne(x => x.Estudiante).WithMany(x => x.Membresias).HasForeignKey(x => x.EstudianteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Perfil>().HasIndex(x => x.UsuarioId).IsUnique();
        modelBuilder.Entity<Perfil>().HasOne(x => x.Usuario).WithOne().HasForeignKey<Perfil>(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<SolicitudPlan>().HasOne(x => x.Estudiante).WithMany().HasForeignKey(x => x.EstudianteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SolicitudPlan>().HasOne(x => x.Entrenador).WithMany().HasForeignKey(x => x.EntrenadorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SolicitudPlan>().HasOne(x => x.Plan).WithOne(x => x.SolicitudPlan).HasForeignKey<PlanActividadFisica>(x => x.SolicitudPlanId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<SolicitudEntrenamientoPrivado>().HasOne(x => x.Estudiante).WithMany().HasForeignKey(x => x.EstudianteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<SolicitudEntrenamientoPrivado>().HasOne(x => x.Entrenador).WithMany().HasForeignKey(x => x.EntrenadorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ClasePrivada>().HasOne(x => x.Estudiante).WithMany().HasForeignKey(x => x.EstudianteId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ClasePrivada>().HasOne(x => x.Entrenador).WithMany().HasForeignKey(x => x.EntrenadorId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<ClasePrivada>().HasOne(x => x.Sala).WithMany().HasForeignKey(x => x.SalaId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Evento>().HasIndex(x => x.Inicio);
        modelBuilder.Entity<Maquina>().HasIndex(x => x.Nombre);
    }
}
