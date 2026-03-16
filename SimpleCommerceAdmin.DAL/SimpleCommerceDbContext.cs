using Microsoft.EntityFrameworkCore;
using SimpleCommerceAdmin.Domain;

namespace SimpleCommerceAdmin.DAL
{
    public class SimpleCommerceDbContext : DbContext
    {
        public SimpleCommerceDbContext(DbContextOptions<SimpleCommerceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories { get; set; }
    }
}
