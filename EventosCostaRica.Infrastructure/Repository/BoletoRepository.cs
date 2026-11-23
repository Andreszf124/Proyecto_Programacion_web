using Microsoft.EntityFrameworkCore;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Data;

namespace EventosCostaRica.Infrastructure.Repository;

public class BoletoRepository : Repository<Boleto>, IBoletoRepository
{
    public BoletoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Boleto>> ObtenerPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Include(b => b.FkeventoNavigation)
            .Where(b => b.Fkusuario == idUsuario)
            .OrderBy(b => b.FkeventoNavigation.Fecha)
            .ThenBy(b => b.Fila)
            .ThenBy(b => b.Numero)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Boleto>> ObtenerPorEventoAsync(int idEvento, CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Where(b => b.Fkevento == idEvento)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> CrearBoletosAsync(List<Boleto> boletos, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(boletos, cancellationToken);
        return await _context.SaveChangesAsync(cancellationToken) == boletos.Count;
    }
}
