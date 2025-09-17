using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using shopping_cart_RodrigoMoran406158.Context;
using shopping_cart_RodrigoMoran406158.Domain;

namespace shopping_cart_RodrigoMoran406158.Repositories
{
    public class DbShoppingCartRepository :IShoppingCartRepository
    {
        private readonly ShoppingCartContext _context;
        public DbShoppingCartRepository(ShoppingCartContext context)
        {
            _context = context;
        }        
        public async Task<Product> CreateAsync(Product dto)
        {
            await _context.Products.AddAsync(dto);
            await _context.SaveChangesAsync();

            return dto;
        }        
        public Task<List<Product>> GetAllAsync()
        {
            return _context.Products.ToListAsync();            
        }
        public async Task<Product> UpdateAsync(Product dto) 
        {
            var product = await _context.Products.FirstOrDefaultAsync(x => dto.Id == x.Id);

            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Name = dto.Name;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            Product product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);

            if(product == null)
            {
                return false;
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}