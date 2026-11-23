using Microsoft.EntityFrameworkCore;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Data;

namespace EventosCostaRica.Infrastructure.Repository;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext context) : base(context)
    {
    }

    protected override IQueryable<Usuario> Consulta()
    {
        return base.Consulta().Include(u => u.FkrolNavigation).OrderBy(u => u.Nombre);
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default)
    {
        return await Consulta().FirstOrDefaultAsync(u => u.Correo == correo, cancellationToken);
    }

    public async Task<bool> ExisteCorreoAsync(string correo, int idUsuario, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking()
            .AnyAsync(u => u.Correo == correo && u.Id != idUsuario, cancellationToken);
    }

    public async Task<bool> TieneBoletosAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        return await _context.Boletos.AsNoTracking()
            .AnyAsync(b => b.Fkusuario == idUsuario, cancellationToken);
    }
}
