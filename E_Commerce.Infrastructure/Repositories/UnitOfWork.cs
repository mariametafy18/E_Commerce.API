using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Infrastructure.Data.Contexts;

namespace E_Commerce.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly Dictionary<string, object> repos = [];
    private readonly ECommerceDbContext dbContext;
    public UnitOfWork(ECommerceDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new()
    {
        var typeName = typeof(TEntity).Name;
        if (repos.TryGetValue(typeName, out var repo))
            return (IGenericRepository<TEntity, TKey>) repos;

        else
        {
            var newRepo = new GenericRepository<TEntity, TKey>(dbContext);
            repos[typeName] = newRepo;
            return newRepo;
        }
    }

    public Task<int> SaveChangerAsync()
    {
        throw new NotImplementedException();
    }
}
