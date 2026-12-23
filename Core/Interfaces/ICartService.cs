
using Core.Entities;

namespace Core.Interfaces
{
    public interface ICartService
    {
        Task<ShoppingCart?> GetCartAsync(string key);

        Task<ShoppingCart?> SetCartAsync(ShoppingCart cart);

        Task<ShoppingCart> DeleteCartAsync(string key);
    }
}