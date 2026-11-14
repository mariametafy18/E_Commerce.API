using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Contracts;

public interface IUnitOfWork
{
    Task<int> SaveChangerAsync();
    IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new();

}
