using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace KuroCMS.Heart.Interfaces
{
  public interface IRepository<T> where T : class
  {
    // Basic CRUD
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    Task<T> AddAsync(T entity);

    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(Guid id);

    // PAgination
    // Task<(IEnumerable<T>, int TotalCount)> GetPageAsync(
    //   int pageNumber,
    //   int pageSize,
    //   Expression<Func<T, bool>>? filter = null,
    //   Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);



    // Utlities
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
  }
}
