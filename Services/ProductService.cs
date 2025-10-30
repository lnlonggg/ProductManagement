using Microsoft.EntityFrameworkCore;
using ProductManagement_LyNgocLong_22103100235.Models;
using ProductManagement_LyNgocLong_22103100235.Repositories.Interfaces;
using ProductManagement_LyNgocLong_22103100235.Services.Interfaces;
using ProductManagement_LyNgocLong_22103100235.ViewModels;

namespace ProductManagement_LyNgocLong_22103100235.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        private const int PageSize = 5; 

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductIndexViewModel> GetPagedProductsAsync(string? searchString, int pageNumber)
        {

            var query = _productRepository.GetAllQueryable(searchString);

            query = query.OrderBy(p => p.Name);

            var totalItems = await query.CountAsync();


            var totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var productsForPage = await query
                .Skip((pageNumber - 1) * PageSize) 
                .Take(PageSize)                   
                .ToListAsync();

            var viewModel = new ProductIndexViewModel
            {
                Products = productsForPage,
                CurrentPage = pageNumber,
                TotalPages = totalPages,
                SearchString = searchString
            };

            return viewModel;
        }
        public Task<Product?> GetProductByIdAsync(int id)
        {
            return _productRepository.GetByIdAsync(id);
        }

        public Task AddProductAsync(Product product)
        {
            return _productRepository.AddAsync(product);
        }

        public Task UpdateProductAsync(Product product)
        {
            return _productRepository.UpdateAsync(product);
        }

        public Task DeleteProductAsync(int id)
        {
            return _productRepository.DeleteAsync(id);
        }
    }
}