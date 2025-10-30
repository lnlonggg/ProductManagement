using Microsoft.EntityFrameworkCore;
using ProductManagement_LyNgocLong_22103100235.Models;

namespace ProductManagement_LyNgocLong_22103100235.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}