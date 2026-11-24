using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Specifications;

public class SpecificationEvaluator
{
    public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> InputQuery, ISpecifications<TEntity, TKey> spec) where TEntity : BaseEntity<TKey>, new()
    {
        var query = InputQuery;

        if (spec != null)
        {
            if(spec.Criteria != null)
                query = query.Where(spec.Criteria);
            
            if (spec.IncludeExpressions.Any())
                query = spec.IncludeExpressions.Aggregate(query, (current, nextExp) => current.Include(nextExp));
            
            if(spec.Orderby != null)
                query = query.OrderBy(spec.Orderby);
           
            if(spec.OrderbyDesc != null)
                query = query.OrderByDescending(spec.OrderbyDesc);

            if(spec.IsPaginated)
                query = query.Skip(spec.Skip).Take(spec.Take);
        
        }
        return query;
    }
}
