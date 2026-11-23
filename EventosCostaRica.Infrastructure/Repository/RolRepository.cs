using Microsoft.EntityFrameworkCore;
using EventosCostaRica.Domain;
using EventosCostaRica.Infrastructure.Data;

namespace EventosCostaRica.Infrastructure.Repository;

public class RolRepository : Repository<Rol>, IRolRepository
{
    public RolRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Rol?> ObtenerPorNombreAsync(string nombre, CancellationToken cancellationToken = default)
    {
        return await Consulta().FirstOrDefaultAsync(r => r.Nombre == nombre, cancellationToken);
    }
}
