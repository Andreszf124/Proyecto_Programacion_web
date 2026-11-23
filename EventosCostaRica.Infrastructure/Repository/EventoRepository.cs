using Microsoft.EntityFrameworkCore;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Data;

namespace EventosCostaRica.Infrastructure.Repository;

public class EventoRepository : Repository<Evento>, IEventoRepository
{
    public EventoRepository(ApplicationDbContext context) : base(context)
    {
    }

    protected override IQueryable<Evento> Consulta()
    {
        return base.Consulta().Include(e => e.Boletos).OrderBy(e => e.Fecha);
    }

    public async Task<List<Evento>> ObtenerProximosAsync(CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Where(e => e.Fecha >= DateTime.Now)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteEventoAsync(string nombre, DateTime fecha, int idEvento, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking()
            .AnyAsync(e => e.Nombre == nombre && e.Fecha == fecha && e.Id != idEvento, cancellationToken);
    }
}
