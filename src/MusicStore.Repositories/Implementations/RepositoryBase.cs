using Microsoft.EntityFrameworkCore;
using MusicStore.Entities;
using MusicStore.Repositories.Abstractions;
using System.Linq.Expressions;

namespace MusicStore.Repositories.Implementations;

public abstract class RepositoryBase<TEntity> : IRepositoryBase<TEntity> where TEntity : EntityBase
{
    protected readonly DbContext context;

    protected RepositoryBase(DbContext context)
    {
        this.context = context;
    }

    public virtual async Task<ICollection<TEntity>> GetAsync()
    {
        return await context.Set<TEntity>()            
            .AsNoTracking()
            .ToListAsync();
    }
    public async Task<ICollection<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate)
    {
        return await context.Set<TEntity>()
            .Where(predicate)
            .AsNoTracking()
            .ToListAsync();
    }
    public async Task<ICollection<TEntity>> GetAsync<TKey>(Expression<Func<TEntity, bool>> predicate, Expression<Func<TEntity, TKey>> orderBy)
    {
        return await context.Set<TEntity>()
            .Where(predicate)
            .OrderBy(orderBy)
            .AsNoTracking()
            .ToListAsync();
    }
    public virtual async Task<TEntity?> GetAsync(int id)
    {
        return await context.Set<TEntity>()
            .FindAsync(id);
    }
    public virtual async Task<int> AddAsync(TEntity entity)
    {
        await context.Set<TEntity>()
            .AddAsync(entity);
        await context.SaveChangesAsync();
        return entity.Id;
        // var affected = await context.SaveChangesAsync();
        // return affected > 0 ? entity.Id : null;
    }
    // public async Task<bool> UpdateAsync()
    public virtual async Task UpdateAsync()
    {
        await context.SaveChangesAsync();
        // var affected = await context.SaveChangesAsync();
        // return affected > 0;
    }
    public async Task DeleteAsync(int id)
    {
        var item = await GetAsync(id);

        if (item is not null)
        {
            item.Status = false;
            await UpdateAsync();
        }
    }
}