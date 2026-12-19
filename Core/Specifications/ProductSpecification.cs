

using Core.Entities;

namespace Core.Specifications
{
    public class ProductSpecification: BaseSpecification<Product>
    {
        public ProductSpecification(ProductsSpecParams specParams): base(x=>
        (string.IsNullOrEmpty(specParams.Search) || x.Name.ToLower().Contains(specParams.Search)) &&
        (!specParams.Brands.Any() || specParams.Brands.Contains(x.Brand)) &&
        (!specParams.Types.Any() || specParams.Types.Contains(x.Type))
        )
        {
            // for pagination
             
             ApplyPaging(specParams.PageSize * (specParams.pageIndex - 1), specParams.PageSize);

           // for filtering 
            switch (specParams.Sort)
            {
                case "priceAsc":
                    AddOrderBy(p => p.Price);
                    break;
                case "priceDesc":
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Name);
                    break;
            }
        }

        
    }
}