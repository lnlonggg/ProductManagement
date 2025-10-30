using Microsoft.EntityFrameworkCore;
using ProductManagement_LyNgocLong_22103100235.Data;
using ProductManagement_LyNgocLong_22103100235.Models;
using ProductManagement_LyNgocLong_22103100235.Repositories.Interfaces;

namespace ProductManagement_LyNgocLong_22103100235.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Product> GetAllQueryable(string? searchString)
        {
            var query = _context.Products.AsQueryable();

   
        if (!string.IsNullOrEmpty(searchString))
        {
        query = query.Where(p => p.Name.Contains(searchString));
        }

        return query;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await GetByIdAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}