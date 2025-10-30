using ProductManagement_LyNgocLong_22103100235.Models;

namespace ProductManagement_LyNgocLong_22103100235.Repositories.Interfaces
{
    public interface IProductRepository
    {
        IQueryable<Product> GetAllQueryable(string? searchString);
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}