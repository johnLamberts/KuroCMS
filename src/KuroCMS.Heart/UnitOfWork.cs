using System;
using KuroCMS.Heart.Interfaces;
using KuroCMS.Heart.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace KuroCMS.Heart;

public class UnitOfWork : IUnitOfWork
{
  private readonly DbContext _context;
  private readonly Dictionary<Type, object> _repositories;
  private IDbContextTransaction? _transaction;

  public UnitOfWork(DbContext context)
  {
    _context = context;
    _repositories = new Dictionary<Type, object>();
  }

  public IRepository<T> Repository<T>() where T : class
  {
    var type = typeof(T);

    if (!_repositories.ContainsKey(type))
    {
      var repositoryType = typeof(Repository<>).MakeGenericType(type);
      var repositoryInstance = Activator.CreateInstance(repositoryType, _context);
      _repositories.Add(type, repositoryInstance!);
    }

    return (IRepository<T>)_repositories[type];
  }

  public async Task<int> SaveChangesAsync()
  {
    return await _context.SaveChangesAsync();
  }


  public async Task BeginTransactionAsync()
  {
    _transaction = await _context.Database.BeginTransactionAsync();
  }

  public async Task CommitTransactionAsync()
  {
    if (_transaction != null)
    {
      await _transaction.CommitAsync();
      await _transaction.DisposeAsync();
      _transaction = null;
    }
  }

  public async Task RollbackTransactionAsync()
  {
    if (_transaction != null)
    {
      await _transaction.RollbackAsync();
      await _transaction.DisposeAsync();
      _transaction = null;
    }
  }

  public void Dispose()
  {
    _transaction?.Dispose();
    _context.Dispose();
  }
}
