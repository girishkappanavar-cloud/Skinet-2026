
using Core.Interfaces;
using System.Linq.Expressions;

namespace Core.Specifications
{
   
    public class BaseSpecification<T>(Expression<Func<T, bool>> ?criteria) : ISpecification<T>
    {
        // private readonly Expression<Func<T, bool>> criteria;
        // public BaseSpecification(Expression<Func<T, bool>> criteria)
        // {
        //     this.criteria = criteria;
        // }
       
        protected BaseSpecification():this(null) {}
        
        public Expression<Func<T, bool>>? Criteria => criteria;

        public Expression<Func<T, object>>? OrderBy {get; private set;} 

        public Expression<Func<T, object>>? OrderByDescending {get; private set;}

        public bool IsDistinct { get; private set; }


  /// <summary>
  /// below 3 lines are for pagination, we will use them in our repository to skip and take the records from the database
  /// </summary>
        public int Take  { get; private set; }
        public int Skip  { get; private set; }

        public bool IsPagingEnabled  { get; private set; }

        public IQueryable<T> ApplyCriteria(IQueryable<T> query)
        {
            if (Criteria != null)
            {
                query = query.Where(Criteria);
            }

            return query;
        }

        protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }

        protected void AddOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
        {
            OrderByDescending = orderByDescendingExpression;
        }

        protected void ApplyDistinct()
        {
            IsDistinct = true;
        }

        // for pagination , we provide functionality to skip and take the records from the database
        protected void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;

            // now we will move to SpecificationEvaluator.cs file to implement the logic for pagination based on the specification provided
        }

    }

    public class BaseSpecification<T,TResult>(Expression<Func<T, bool>>? criteria): BaseSpecification<T>(criteria), ISpecification<T,TResult>
    {
        protected BaseSpecification():this(null) {}

        public Expression<Func<T, TResult>>? Select {get; private set;}

        protected void AddSelect(Expression<Func<T, TResult>> selectExpression)
        {
            Select = selectExpression;
        }
    }
}