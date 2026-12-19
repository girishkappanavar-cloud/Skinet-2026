

using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Data
{

    public class SpecificationEvaluator<T> where T : BaseEntity
    {

        // this dont use projection, it returns the entity itself, so we use ISpecification<T> instead of ISpecification<T,TResult>
        public static IQueryable<T> GetQuery(IQueryable<T> query, ISpecification<T> spec)
        { //static allows to use GetQuery without creating an instance of SpecificationEvaluator
            

            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria); // this is similar to x=>x.brand==brand
                // this is where we built specification query which is passed to database to get the filtered data
            }

            if (spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy);
            }

            if (spec.OrderByDescending != null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }

            if (spec.IsDistinct)
            {
                query = query.Distinct();
            }

            //pagination logic
            if (spec.IsPagingEnabled)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            return query;
        }
        

         // this uses projection to select only the required fields from the database instead of selecting all the fields of the entity
         public static IQueryable<TResult> GetQuery<TSpec, TResult>(IQueryable<T> query, ISpecification<T, TResult> spec)
        {
            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria); // this is similar to x=>x.brand==brand
                // this is where we built specification query which is passed to database to get the filtered data
            }

            if (spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy);
            }

            if (spec.OrderByDescending != null)
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }
          
          var  selectQuery = query as IQueryable<TResult>;
           
            if (spec.Select != null)
            {
                selectQuery = query.Select(spec.Select);
            }

            if (spec.IsDistinct)
            {
                selectQuery = selectQuery?.Distinct();
            }
         
            //pagination logic
            if (spec.IsPagingEnabled)
            {
                selectQuery = selectQuery?.Skip(spec.Skip).Take(spec.Take);

                // now we will set or define the pagination parameters in  productSpecParams.cs file 
            }

            return selectQuery??query.Cast<TResult>();
        }
    }

   
}