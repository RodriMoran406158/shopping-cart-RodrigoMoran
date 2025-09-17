using shopping_cart_RodrigoMoran406158.Domain;

namespace shopping_cart_RodrigoMoran406158.Repositories
{
    public interface IShoppingCartRepository
    {
        Task<Product> CreateAsync(Product dto);
        Task<List<Product>> GetAllAsync();
        Task<Product> UpdateAsync(Product dto);
        Task<bool>DeleteAsync(int id);
    }
}
