using Microsoft.EntityFrameworkCore;
using ProductManagement_LyNgocLong_22103100235.Models;

namespace ProductManagement_LyNgocLong_22103100235.Data
{
    public static class DataSeeder
    {
        public static void Seed(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                if (context.Products.Any())
                {
                    return;
                }

                var random = new Random();
                var products = new List<Product>();

                for (int i = 1; i <= 20; i++)
                {
                    products.Add(new Product
                    {
                        Name = $"Sản phẩm {i}",
                        Price = random.Next(100, 2000) * 1000,
                        Stock = random.Next(0, 100),
                        Description = $"Mô tả cho sản phẩm {i}"
                    });
                }

                context.Products.AddRange(products);

                context.SaveChanges();
            }
        }
    }
}