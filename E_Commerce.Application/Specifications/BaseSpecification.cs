using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using System.Linq.Expressions;

namespace E_Commerce.Application.Specifications
{
    public abstract class BaseSpecification<TEntity, TKey> : ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>, new()
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];
        public Expression<Func<TEntity, bool>> Criteria { get; private set; }
        public Expression<Func<TEntity, object>> Orderby { get; private set; }
        public Expression<Func<TEntity, object>> OrderbyDesc { get; private set; }

        protected BaseSpecification(Expression<Func<TEntity, bool>> condition)
        {
            Criteria = condition;
        }
        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByExpression)
        {
            Orderby = OrderByExpression;
        }
        protected void AddOrderByDesc(Expression<Func<TEntity, object>> OrderByDescExpression)
        {
            OrderbyDesc = OrderByDescExpression;
        }
        //protected void AddCriteria(Expression<Func<TEntity, bool>> condition)
        //{
        //    Criteria = condition;
        //}
        protected void AddInclude(Expression<Func<TEntity, object>> include)
        {
            IncludeExpressions.Add(include);
        }
    }
}
