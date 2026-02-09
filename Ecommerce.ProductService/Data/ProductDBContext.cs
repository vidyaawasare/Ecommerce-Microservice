using Microsoft.EntityFrameworkCore;
using Ecommerce.Model;
namespace Ecommerce.ProductService.Data
{
    public class ProductDBContext:DbContext
    {

        public ProductDBContext(DbContextOptions<ProductDBContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductsModel>().HasData(new ProductsModel { id=1,name="Shirt",quantity=20,price=20});
            modelBuilder.Entity<ProductsModel>().HasData(new ProductsModel { id = 2, name = "Pant", quantity = 50, price = 50 });
            modelBuilder.Entity<ProductsModel>().HasData(new ProductsModel { id = 3, name = "Polo", quantity = 100, price = 100 });

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<ProductsModel> Products { get; set; }
    }
}
