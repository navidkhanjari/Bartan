using System.Linq.Expressions;

namespace DataLayer.Repositories;

public interface IGenericRepository<T> where T : class
{
    IQueryable<T> AsQueryable { get; }
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetByPredicate(Expression<Func<T, bool>> predicate);
    Task<T?> GetByPredicate(Expression<Func<T, bool>> predicate, string includes = "");

    Task<ICollection<T>> GetAllAsync(Expression<Func<T, bool>> predicate);
    Task<ICollection<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string includes = "", int? takeEntities = null);
    Task<ICollection<T>> GetAllAsync(Expression<Func<T, bool>> predicate, int takeEntities);
    Task<IEnumerable<T>> GetAllAsync();
    Task InsertAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<bool> SaveChangesAsync();
}