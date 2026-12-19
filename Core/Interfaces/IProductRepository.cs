// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
using Core.Entities;


namespace Core.Interfaces
{
    public interface IProductRepository
    {
        
        Task<IReadOnlyList<Product>> GetProductsAsync(string ? brand,string ? type,string ? sort);  // brand and tpye are optional parameters because we are going to use them for filtering the products based on brand and type.
        Task<Product?> GetProductByIdAsync(int id);

        Task<IReadOnlyList<string>> GetBrandsAsync();
        Task<IReadOnlyList<string>> GetTypesAsync();

        // below are not asynchronous because here it is just entity framework tracking the entity and not doing any database operations until save changes is called
        void AddProduct(Product product);
        void UpdateProduct(Product product);   

        void DeleteProduct(Product product);

        bool ProductExists(int id);
        Task<bool> SaveChangesAsync();
    }
}