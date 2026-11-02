using Microsoft.EntityFrameworkCore;
using Proyecto_Programacion_web.Application.Interfaces;
using Proyecto_Programacion_web.Infrastructure.Data;

namespace Proyecto_Programacion_web.Infrastructure.Repositories;

public sealed class Repository<T>(GymDbContext context) : IRepository<T> where T : class
{
    private readonly DbSet<T> _set = context.Set<T>();

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default) => await _set.ToListAsync(cancellationToken);
    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _set.FindAsync([id], cancellationToken).AsTask();
    public Task AddAsync(T entity, CancellationToken cancellationToken = default) => _set.AddAsync(entity, cancellationToken).AsTask();
    public void Update(T entity) => _set.Update(entity);
    public void Remove(T entity) => _set.Remove(entity);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}
