using ProductManagement_LyNgocLong_22103100235.Models;

namespace ProductManagement_LyNgocLong_22103100235.ViewModels
{
    public class ProductIndexViewModel
    {

        public IEnumerable<Product> Products { get; set; } = new List<Product>();

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? SearchString { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}