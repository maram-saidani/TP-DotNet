using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace MovieRental.Repositories;

public class GenericRepository<TContext, T>
    : IGenericRepository<T>
    where TContext : DbContext
    where T : class
{
    protected readonly TContext Context;
    protected readonly DbSet<T> Set;

    public GenericRepository(TContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
        => await Set.AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(object id)
        => await Set.FindAsync(id);

    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate)
        => await Set.AsNoTracking().Where(predicate).ToListAsync();

    public async Task AddAsync(T entity)
        => await Set.AddAsync(entity);

    public void Update(T entity)
        => Set.Update(entity);

    public void Remove(T entity)
        => Set.Remove(entity);

    public IQueryable<T> Query()
        => Set.AsQueryable();
}