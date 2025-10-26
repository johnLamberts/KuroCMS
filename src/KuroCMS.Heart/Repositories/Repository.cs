using System;
using System.Linq.Expressions;
using KuroCMS.Heart.Interfaces;
using KuroCMS.Heart.Models;
using Microsoft.EntityFrameworkCore;


namespace KuroCMS.Heart.Repositories
{
  public class Repository<T> : IRepository<T> where T : BaseEntity
  {
    protected readonly DbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(DbContext context)
    {
      _context = context;
      _dbSet = context.Set<T>();
    }


    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
      return await _dbSet
                   .AsNoTracking()
                   .FirstOrDefaultAsync(e => e.Id == id && !e.isDeleted);
    }


    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
      return await _dbSet
                    .AsNoTracking()
                    .Where(e => !e.isDeleted)
                    .ToListAsync();
    }


    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
      return await _dbSet
                  .AsNoTracking()
                  .Where(predicate)
                  .Where(e => !e.isDeleted)
                  .ToListAsync();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
      entity.ModifiedDate = DateTime.UtcNow;
      _dbSet.Update(entity);
      await _context.SaveChangesAsync();
      return entity;
    }
    public virtual async Task<T> UpdateAsync(T entity)
    {
      entity.ModifiedDate = DateTime.UtcNow;
      _dbSet.Update(entity);
      await _context.SaveChangesAsync();
      return entity;
    }

    public virtual async Task<bool> DeleteAsync(Guid id)
    {
      var entity = await _dbSet.FirstOrDefaultAsync(e => e.Id == id);

      if (entity == null) return false;

      // Operations will now begin - 
      // This is not typical delete that will
      // permanently removes the data on the Database
      entity.isDeleted = true;
      entity.ModifiedDate = DateTime.UtcNow;
      await _context.SaveChangesAsync();
      return true;
    }

    public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate)
    {
      if (predicate == null)
        return await _dbSet.Where(e => !e.isDeleted).CountAsync();

      return await _dbSet.Where(predicate).Where(e => !e.isDeleted).CountAsync();
    }


    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
      return await _dbSet.Where(predicate).Where(e => !e.isDeleted).AnyAsync();
    }

  }
}
