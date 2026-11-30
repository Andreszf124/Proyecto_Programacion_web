using Microsoft.EntityFrameworkCore;
using EventosCostaRica.Domain;

namespace EventosCostaRica.Infrastructure.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Rol> Roles { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Evento> Eventos { get; set; }

    public virtual DbSet<Boleto> Boletos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.ToTable("Rol");

            entity.HasIndex(e => e.Nombre, "UQ_Rol_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");

            entity.HasIndex(e => e.Correo, "UQ_Usuario_Correo").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Correo).HasMaxLength(150);
            entity.Property(e => e.Contrasena).HasMaxLength(200);
            entity.Property(e => e.Fkrol).HasColumnName("FKRol");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(datetime('now', 'localtime'))")
                .HasColumnType("DATETIME");

            entity.HasOne(d => d.FkrolNavigation).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Fkrol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Rol");
        });

        modelBuilder.Entity<Evento>(entity =>
        {
            entity.ToTable("Evento");

            entity.HasIndex(e => new { e.Nombre, e.Fecha }, "UQ_Evento_Nombre_Fecha").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.Lugar).HasMaxLength(150);
            entity.Property(e => e.Banner).HasMaxLength(500);
            entity.Property(e => e.Precio).HasColumnType("DECIMAL(10,2)");
            entity.Property(e => e.Fecha).HasColumnType("DATETIME");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(datetime('now', 'localtime'))")
                .HasColumnType("DATETIME");
        });

        modelBuilder.Entity<Boleto>(entity =>
        {
            entity.ToTable("Boleto");

            entity.HasIndex(e => new { e.Fkevento, e.Fila, e.Numero }, "UQ_Boleto_Asiento").IsUnique();
            entity.HasIndex(e => e.Fkusuario, "IX_Boleto_FKUsuario");

            entity.Property(e => e.Fkevento).HasColumnName("FKEvento");
            entity.Property(e => e.Fkusuario).HasColumnName("FKUsuario");
            entity.Property(e => e.Fila).HasMaxLength(1).IsFixedLength();
            entity.Property(e => e.FechaCompra)
                .HasDefaultValueSql("(datetime('now', 'localtime'))")
                .HasColumnType("DATETIME");

            entity.HasOne(d => d.FkeventoNavigation).WithMany(p => p.Boletos)
                .HasForeignKey(d => d.Fkevento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Boleto_Evento");

            entity.HasOne(d => d.FkusuarioNavigation).WithMany(p => p.Boletos)
                .HasForeignKey(d => d.Fkusuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Boleto_Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
