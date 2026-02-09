using Microsoft.EntityFrameworkCore;
using ProductCatalogMVC_Assignment2.Models;

namespace ProductCatalogMVC_Assignment2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<Product> Products { get; set; } = default!;
    }
}
