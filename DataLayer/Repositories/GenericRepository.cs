using System.Collections.Generic;
using System.Linq.Expressions;
using DataLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ApplicationContext _context;
    protected readonly DbSet<T?> _dbSet;

    public GenericRepository(ApplicationContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public virtual IQueryable<T> AsQueryable => _dbSet;

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<T?> GetByPredicate(Expression<Func<T, bool>> predicate)
    {
        var result = await _dbSet.Where(predicate).SingleOrDefaultAsync();

        return result;
    }

    public async Task<T?> GetByPredicate(Expression<Func<T, bool>> predicate, string includes = "")
    {
        var result = _dbSet.AsNoTracking().Where(predicate);

        if (includes != "")
        {
            foreach (string include in includes.Split(','))
            {
                result = result.Include(include);
            }
        }

        return await result.SingleOrDefaultAsync();
    }

    public async Task<ICollection<T>> GetAllAsync(Expression<Func<T, bool>> predicate)
    {
        var result = await _dbSet.Where(predicate).ToListAsync();

        return result;
    }

    public async Task<ICollection<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string includes = "", int? takeEntities = null)
    {
        var query = _dbSet.AsNoTracking();

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        if (orderBy != null)
        {
            query = orderBy(query);

        }

        if (includes != "")
        {
            foreach (string include in includes.Split(','))
            {
                query = query.Include(include);
            }
        }

        if (takeEntities != null)
        {
            return await query.Take((int)takeEntities).ToListAsync();
        }
        else
        {
            return await query.ToListAsync();
        }
    }

    public async Task<ICollection<T>> GetAllAsync(Expression<Func<T, bool>> predicate, int takeEntities)
    {
        var result = await _dbSet.AsNoTracking().Where(predicate).Take(takeEntities).ToListAsync();

        return result;
    }

    public async Task<IEnumerable<T?>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task InsertAsync(T? entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T? entity)
    {
        _dbSet.Update(entity);
    }

    public void Delete(T? entity)
    {
        _dbSet.Remove(entity);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}