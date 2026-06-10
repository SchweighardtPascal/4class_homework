namespace Base.Persistence;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

using Base.Core.Contracts;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class, IEntityObject
{
    public GenericRepository(DbContext context)
    {
        Context = context;
        DbSet   = context.Set<TEntity>();
    }

    public    DbContext      Context { get; }
    protected DbSet<TEntity> DbSet   { get; }

    public async Task<TEntity?> GetByIdAsync(int id, params string[]? includeProperties)
    {
        if (includeProperties != null)
        {
            IQueryable<TEntity> query                                 = DbSet;
            foreach (var includeProperty in includeProperties!) query = query.Include(includeProperty);

            query = query.Where(e => e.Id == id);
            return await query.SingleOrDefaultAsync();
        }

        var findTask = await DbSet.FindAsync(id);
        return findTask;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await DbSet.AnyAsync(e => e.Id == id);
    }

    public void Remove(TEntity entity)
    {
        DbSet.Remove(entity);
    }

    public EntityEntry<TEntity> Attach(TEntity entity)
    {
        return DbSet.Attach(entity);
    }

    public async Task<EntityEntry<TEntity>> AddAsync(TEntity entity)
    {
        return await DbSet.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<TEntity> entities)
    {
        await DbSet.AddRangeAsync(entities);
    }

    public bool Exists(int id)
    {
        return DbSet.Any(e => e.Id == id);
    }

    public bool HasChanges()
    {
        return Context.ChangeTracker.HasChanges();
    }

    public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? filter = null)
    {
        IQueryable<TEntity> query = DbSet;
        if (filter != null) query = query.Where(filter);

        return await query.CountAsync();
    }

    #region GetAsync

    public async Task<IList<TEntity>> GetNoTrackingAsync(
        Expression<Func<TEntity, bool>>?                       filter  = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        params string[]                                        includeProperties)
    {
        return await GetAsync(DbSet.AsNoTracking(), filter, orderBy, includeProperties);
    }

    public async Task<IList<TEntity>> GetAsync(
        Expression<Func<TEntity, bool>>?                       filter  = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        params string[]                                        includeProperties)
    {
        return await GetAsync(DbSet, filter, orderBy, includeProperties);
    }

    public async Task<IList<TEntity>> GetAsync(
        IQueryable<TEntity>                                    query,
        Expression<Func<TEntity, bool>>?                       filter  = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        params string[]                                        includeProperties)
    {
        if (filter != null) query = query.Where(filter);

        foreach (var includeProperty in includeProperties!) query = query.Include(includeProperty);

        if (orderBy != null) return await orderBy(query).ToListAsync();

        return await query.ToListAsync();
    }

    #endregion
}