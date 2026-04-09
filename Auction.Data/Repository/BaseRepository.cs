using System.Linq.Expressions;
using Auction.Core.Interface.Repository;
using Auction.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Auction.Data.Repository;

public abstract class BaseRepository<T>(ApplicationDbContext context) : IBaseRepository<T> where T : class
{
    protected readonly ApplicationDbContext Context = context;
    protected readonly DbSet<T> DbSet = context.Set<T>();

    public virtual async Task<T> CreateAsync(T entity)
    {
        await DbSet.AddAsync(entity);
        return entity;
    }

    public virtual Task<T> UpdateAsync(T entity)
    {
        DbSet.Update(entity);
        return Task.FromResult(entity);
    }

    public virtual Task DeleteAsync(T entity)
    {
        DbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync() => await DbSet.AsNoTracking().ToListAsync();
    public virtual async Task<T?> GetByIdAsync(int id) => await DbSet.FindAsync(id);
    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await DbSet.AsNoTracking().Where(predicate).ToListAsync();
    public virtual IQueryable<T> Query() => DbSet.AsQueryable();
    public virtual async Task SaveAsync() => await Context.SaveChangesAsync();
}
