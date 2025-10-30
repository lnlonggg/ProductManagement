using ProductManagement_LyNgocLong_22103100235.Models;
using ProductManagement_LyNgocLong_22103100235.ViewModels;
namespace ProductManagement_LyNgocLong_22103100235.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductIndexViewModel> GetPagedProductsAsync(string? searchString, int pageNumber);
        Task<Product?> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }
}